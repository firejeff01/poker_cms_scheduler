using System.Text.Json;
using MaxMind.GeoIP2;
using MaxMind.GeoIP2.Responses;
using Poker.CMS.Common.Enums;
using Poker.CMS.Scheduler.Api.ApplicationServices.Interface;
using Poker.CMS.Scheduler.Api.Models;
using Poker.CMS.Scheduler.Domain.DTO;
using Poker.CMS.Scheduler.Domain.Helper;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasSysLog;
using Poker.CMS.Scheduler.Infrastructure.Publishers.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSys.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasSysLog.Interface;
using PlayerAttributeFilter = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerAttributeLog.Filter;

namespace Poker.CMS.Scheduler.Api.ApplicationServices.Jobs
{
    public class LoginSecurityTask : IScheduledJob
    {
        private static readonly TimeZoneInfo _taipeiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Taipei Standard Time");
        private readonly ILoginLogRepository _loginLogRepo;
        private readonly IAccountRepository _accountRepository;
        private readonly IRiskEventRepository _riskEventRepo;
        private readonly IPlayerAttributeLogRepository _playerAttrLogRepo;
        private readonly IPlayerFeatureThresholdRepository _playerFeatureThresholdRepo;
        private readonly IRiskEventPublisher _riskPublisher;
        private readonly ILogger<LoginSecurityTask> _logger;
        private readonly IConfiguration _config;
        private readonly DatabaseReader _geoReader; 
        private Dictionary<long, PlayerAttributeLog> _playerAttrDict;
        private Dictionary<string, FeatureThreshold> _thresholdsDict;

        public LoginSecurityTask(ILogger<LoginSecurityTask> logger, ILoginLogRepository loginLogRepo, IRiskEventRepository riskEventRepo, IConfiguration config, IAccountRepository accountRepository, IPlayerAttributeLogRepository playerAttrLogRepo, IPlayerFeatureThresholdRepository playerFeatureThresholdRepo, IRiskEventPublisher riskPublisher)
        {
            _logger = logger;
            _config = config;
            _loginLogRepo = loginLogRepo;
            _riskEventRepo = riskEventRepo;
            _accountRepository = accountRepository;
            _playerAttrLogRepo = playerAttrLogRepo;
            _playerFeatureThresholdRepo = playerFeatureThresholdRepo;
            _riskPublisher = riskPublisher;

            var geoIpDbPath = Path.Combine(AppContext.BaseDirectory, "GeoIP", "GeoLite2-City.mmdb");
            _geoReader = new DatabaseReader(geoIpDbPath);
        }

        public async Task ExecuteAsync()
        {
            _thresholdsDict = (await _playerFeatureThresholdRepo.GetAllAsync())
                .ToDictionary(
                    t => t.FeatureName,
                    t => new FeatureThreshold(t.ThresholdValue, t.Comparison)
                );

            var (timeFrom, timeTo) = GetAlignedTimeRange(minutesBack: _config.GetValue<int?>("LoginLog:Interval") ?? 30, interval: 5);
            _logger.LogInformation($"LoginLogAsync completed Start. Range: {timeFrom:yyyy-MM-dd HH:mm:ss} ~ {timeTo:yyyy-MM-dd HH:mm:ss}");
            try
            {
                var result = await _loginLogRepo.GetListAsync(timeFrom, timeTo);
                _logger.LogInformation($"LoginLogAsync completed Count: {result?.Count()}");


                if (result != null && result.Any())
                {
                    var uids = result.Select(x => x.Uid).ToHashSet();
                    _playerAttrDict = await _playerAttrLogRepo.GetPlayerAttrDictAsync(new PlayerAttributeFilter { Uids = uids });

                    var risks = new List<RiskEvent>();
                    // 多帳號
                    risks.AddRange(await MultiAccount(result));

                    // 共用帳號
                    risks.AddRange(await DetectSharedAccounts(result));

                    // 異地登入
                    risks.AddRange(await DetectRemoteLogin(result));

                    if (risks.Count > 0) {
                        await _riskEventRepo.InsertAsync(risks);

                        await _riskPublisher.PublishAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            _logger.LogInformation($"LoginLogAsync completed End.");
        }

        #region 多帳號
        private async Task<List<RiskEvent>> MultiAccount(IEnumerable<LoginLog> logs)
        {
            // 多帳號限制數量，預設 3個
            //var multiAccountLimit = _config.GetValue<int?>("LoginLog:MultiAccountLimit") ?? 3;
            var threshold = _thresholdsDict["MultiAccountDeviceLoginCount"];
            // 同設備登入多帳號 → 同一台裝置（machine_code）登入 multiAccountLimit 個以上不同帳號
            var suspiciousLogins = logs
                .Where(x => !string.IsNullOrEmpty(x.MachineCode))
                .GroupBy(x => x.MachineCode)
                .Where(g => RuleHelper.Compare(g.Select(x => x.Uid).Distinct().Count(), threshold.Value, threshold.Comparison))
                .ToList();

            var riskEvents = new List<RiskEvent>() ;

            foreach (var group in suspiciousLogins)
            {
                var machineCode = group.Key;
                var logins = group.OrderBy(x => x.CreateTime).ToList();

                var mainUid = logins.First();
                var sub_uid = logins.Where(x => x.Uid != mainUid.Uid).Select(e => e.Uid).Distinct().ToList();

                var accounts = await _accountRepository.GetAccountByUidAsync([.. sub_uid.Prepend(mainUid.Uid)]);
                var accountsDict = accounts.ToDictionary(a => a.Uid, a => a.Nickname);

                var playerAttribute = _playerAttrDict.GetValueOrDefault(mainUid.Uid);

                riskEvents.Add(new RiskEvent
                {
                    EventLv = RiskEventLv.Medium,
                    EventType = RiskEventType.MultiAccount,
                    PlayerUid = mainUid.Uid,
                    PlayerLv = playerAttribute.PlayerLevel,
                    IsHighProfit = playerAttribute.IsHighProfit,
                    IsSuspicious = playerAttribute.IsSuspicious,
                    IsAI = playerAttribute.IsAI,
                    EventDetail = JsonSerializer.Serialize(new
                    {
                        main_account = new {
                            uid = mainUid.Uid,
                            nickname = accountsDict.GetValueOrDefault(mainUid.Uid) ?? ""
                        },
                        related_accounts = sub_uid.Select(e => new { 
                            uid = e,
                            nickname = accountsDict.GetValueOrDefault(e) ?? ""
                        }).ToList(),
                        ip = mainUid.Ip,
                        device = machineCode,
                        login_time = mainUid.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
                    })
                });
            }

            return riskEvents;
        }
        #endregion

        #region 共用帳號
        private async Task<List<RiskEvent>> DetectSharedAccounts(IEnumerable<LoginLog> logs)
        {
            var result = new List<RiskEvent>();

            var windowMinutes = _config.GetValue<int?>("LoginLog:WindowMinutes") ?? 5;
            var minIpThreshold = _thresholdsDict["SharedAccountIpDeviceCount"];
            var minCityThreshold = _thresholdsDict["SharedAccountIpDeviceCount"];
            var minDeviceThreshold = _thresholdsDict["SharedAccountIpDeviceCount"];
            var quickSwitchSeconds = _config.GetValue<int?>("LoginLog:QuickSwitchSeconds") ?? 60;
            var switchThreshold = _thresholdsDict["SharedAccountSwitchCount"];

            var accountGroups = logs
                    .Where(x => !string.IsNullOrEmpty(x.Ip) && !string.IsNullOrEmpty(x.MachineCode))
                    .GroupBy(x => x.Uid);

            foreach (var group in accountGroups)
            {
                var playerAttribute = _playerAttrDict.GetValueOrDefault(group.Key);

                var sortedLogs = group.OrderBy(x => x.CreateTime).ToList();

                int left = 0;

                for (int right = 0; right < sortedLogs.Count; right++)
                {
                    while ((sortedLogs[right].CreateTime - sortedLogs[left].CreateTime).TotalMinutes >= windowMinutes)
                    {
                        left++;
                    }

                    var window = sortedLogs.GetRange(left, right - left + 1);

                    var records = window.Select(x => new DetectSharedRecord
                    {
                        MachineCode = x.MachineCode,
                        LoginTime = x.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
                    }).ToList();

                    var distinctIps = window.Select(x => x.Ip).Distinct().ToList();
                    var cityCount = distinctIps.Select(GetCityByIp).Where(c => !string.IsNullOrEmpty(c)).Distinct().Count();
                    var deviceCount = window.Select(x => x.MachineCode).Distinct().Count();

                    if (RuleHelper.Compare(distinctIps.Count, minIpThreshold.Value, minIpThreshold.Comparison) &&
                        RuleHelper.Compare(cityCount, minCityThreshold.Value, minCityThreshold.Comparison) &&
                        RuleHelper.Compare(deviceCount, minDeviceThreshold.Value, minDeviceThreshold.Comparison))
                    {
                        result.Add(new RiskEvent
                        {
                            EventLv = RiskEventLv.High,
                            EventType = RiskEventType.SharedAccount,
                            PlayerUid = group.Key,
                            PlayerLv = playerAttribute.PlayerLevel,
                            IsHighProfit = playerAttribute.IsHighProfit,
                            IsSuspicious = playerAttribute.IsSuspicious,
                            IsAI = playerAttribute.IsAI,
                            EventDetail = JsonSerializer.Serialize(new DetectShared
                            {
                                Reason = SharedAccountType.MultiCityDeviceSameTime,
                                Recoeds = records
                            })
                        });
                        continue;
                    }


                    // 條件 2：極短時間異地登入
                    for (int i = 1; i < window.Count; i++)
                    {
                        var prev = window[i - 1];
                        var curr = window[i];
                        if ((curr.CreateTime - prev.CreateTime).TotalSeconds <= quickSwitchSeconds)
                        {
                            if (GetCityByIp(curr.Ip) != GetCityByIp(prev.Ip))
                            {
                                result.Add(new RiskEvent
                                {
                                    EventLv = RiskEventLv.High,
                                    EventType = RiskEventType.SharedAccount,
                                    PlayerUid = group.Key,
                                    PlayerLv = playerAttribute.PlayerLevel,
                                    IsHighProfit = playerAttribute.IsHighProfit,
                                    IsSuspicious = playerAttribute.IsSuspicious,
                                    IsAI = playerAttribute.IsAI,
                                    EventDetail = JsonSerializer.Serialize(new DetectShared
                                    {
                                        Reason = SharedAccountType.RapidLocationChange,
                                        Recoeds = records
                                    })
                                });
                                break;
                            }
                        }
                    }

                    // 條件 3：IP 或裝置切換超過 3 次
                    var ipSwitches = CountSwitches(window.Select(x => x.Ip));
                    var deviceSwitches = CountSwitches(window.Select(x => x.MachineCode));

                    if (RuleHelper.Compare(ipSwitches, switchThreshold.Value, switchThreshold.Comparison) &&
                        RuleHelper.Compare(deviceSwitches, switchThreshold.Value, switchThreshold.Comparison))
                    {
                        result.Add(new RiskEvent
                        {
                            EventLv = RiskEventLv.High,
                            EventType = RiskEventType.SharedAccount,
                            PlayerUid = group.Key,
                            PlayerLv = playerAttribute.PlayerLevel,
                            IsHighProfit = playerAttribute.IsHighProfit,
                            IsSuspicious = playerAttribute.IsSuspicious,
                            IsAI = playerAttribute.IsAI,
                            EventDetail = JsonSerializer.Serialize(new DetectShared
                            {
                                Reason = SharedAccountType.FrequentIpOrDeviceSwitch,
                                Recoeds = records
                            })
                        });
                    }
                }
            }

            if (result.Count > 0) { 
                var accounts = await _accountRepository.GetAccountByUidAsync([.. result.Select(e => e.PlayerUid)]);
                var accountsDict = accounts.ToDictionary(a => a.Uid, a => a.Nickname);

                result.ForEach(e =>
                {
                    var detail = JsonSerializer.Deserialize<DetectShared>(e.EventDetail);
                    e.EventDetail = JsonSerializer.Serialize(new {
                        main_account = new { 
                            uid = e.PlayerUid,
                            nickname = accountsDict.GetValueOrDefault(e.PlayerUid) ?? ""
                        },
                        device_fingerprints = detail?.Recoeds!.Select(d => new {
                            fingerprint = d.MachineCode,
                            login_time = d.LoginTime,
                            resson = detail.Reason
                        }).ToList()
                    });
                });
            }
            return result;
        }

        private string GetCityByIp(string ip)
        {
            try
            {
                CityResponse response = _geoReader.City(ip);
                return response?.City?.Name ?? response?.Country?.Name ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private static int CountSwitches(IEnumerable<string> sequence)
        {
            string? prev = null;
            int switches = 0;

            foreach (var item in sequence)
            {
                if (prev != null && item != prev)
                    switches++;

                prev = item;
            }

            return switches;
        }
        #endregion

        #region 異地登入
        private async Task<List<RiskEvent>> DetectRemoteLogin(IEnumerable<LoginLog> logs)
        {
            var result = new List<RiskEvent>();
            var distanceThreshold = _thresholdsDict["RemoteLoginDistance"];
            var accountGroups = logs
                    .Where(x => !string.IsNullOrEmpty(x.Ip) && !string.IsNullOrEmpty(x.MachineCode))
                    .GroupBy(x => x.Uid);

            foreach (var group in accountGroups)
            {
                var sortedLogs = group.OrderBy(x => x.CreateTime).ToList();
                var abnormalLogins = new List<DetectRemote>();
                var addedSet = new HashSet<string>();

                for (int i = 0; i < sortedLogs.Count - 1; i++)
                {
                    var log1 = sortedLogs[i];
                    var loc1 = GetLocationByIp(log1.Ip);
                    if (loc1 == null) continue;

                    for (int j = i + 1; j < sortedLogs.Count; j++)
                    {
                        var log2 = sortedLogs[j];
                        var loc2 = GetLocationByIp(log2.Ip);

                        if (loc2 == null) continue;

                        var distance = (decimal)GetDistanceKm(loc1.Value.lat, loc1.Value.lon, loc2.Value.lat, loc2.Value.lon);

                        bool isRemote = RuleHelper.Compare(distance, distanceThreshold.Value, distanceThreshold.Comparison);
                        bool deviceChanged = log1.MachineCode != log2.MachineCode;

                        if (isRemote || deviceChanged)
                        {
                            var key1 = $"{log1.Ip}_{log1.CreateTime:yyyyMMddHHmmss}";
                            if (addedSet.Add(key1))
                            {
                                abnormalLogins.Add(new DetectRemote
                                {
                                    Ip = log1.Ip,
                                    LoginTime = log1.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
                                });
                            }

                            var key2 = $"{log2.Ip}_{log2.CreateTime:yyyyMMddHHmmss}";
                            if (addedSet.Add(key2))
                            {
                                abnormalLogins.Add(new DetectRemote
                                {
                                    Ip = log2.Ip,
                                    LoginTime = log2.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
                                });
                            }
                        }
                    }
                }


                if (abnormalLogins.Count > 0)
                {
                    var firstLog = sortedLogs.First();
                    var accounts = await _accountRepository.GetAccountByUidAsync([firstLog.Uid]);
                    var playerAttribute = _playerAttrDict.GetValueOrDefault(firstLog.Uid);

                    result.Add(new RiskEvent
                    {
                        EventLv = RiskEventLv.High,
                        EventType = RiskEventType.SuspiciousLogin,
                        PlayerUid = firstLog.Uid,
                        PlayerLv = playerAttribute.PlayerLevel,
                        IsHighProfit = playerAttribute.IsHighProfit,
                        IsSuspicious = playerAttribute.IsSuspicious,
                        IsAI = playerAttribute.IsAI,
                        EventDetail = JsonSerializer.Serialize(new
                        {
                            main_account = new
                            {
                                uid = firstLog.Uid,
                                nickname = accounts.FirstOrDefault()?.Nickname ?? "",
                            },
                            device_fingerprints = abnormalLogins.Select(e => new {
                                ip = e.Ip,
                                login_time = e.LoginTime
                            }).ToList(),
                        })
                    });
                }
            }

            return result;
        }

        private (double lat, double lon)? GetLocationByIp(string ip)
        {
            try
            {
                var response = _geoReader.City(ip);
                var loc = response?.Location;

                if (loc?.Latitude != null && loc.Longitude != null)
                {
                    return (loc.Latitude.Value, loc.Longitude.Value);
                }
            }
            catch { }

            return null;
        }

        // Haversine 公式
        private static double GetDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // 地球半徑 km
            var dLat = DegreeToRadian(lat2 - lat1);
            var dLon = DegreeToRadian(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(DegreeToRadian(lat1)) * Math.Cos(DegreeToRadian(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double DegreeToRadian(double deg)
        {
            return deg * (Math.PI / 180);
        }
        #endregion


        /// <summary>
        /// 對齊現在時間到最近整 N 分鐘，並往前推 M 分鐘產生時間區間
        /// </summary>
        private static (DateTime timeFrom, DateTime timeTo) GetAlignedTimeRange(int minutesBack, int interval)
        {
            // 拿現在的台灣時間
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _taipeiTimeZone);

            // 對齊到最近的 interval 分鐘
            var alignedTimeTo = new DateTime(
                now.Year,
                now.Month,
                now.Day,
                now.Hour,
                now.Minute / interval * interval,
                0);

            var alignedTimeFrom = alignedTimeTo.AddMinutes(-minutesBack);

            return (alignedTimeFrom, alignedTimeTo);
        }
    }
}
