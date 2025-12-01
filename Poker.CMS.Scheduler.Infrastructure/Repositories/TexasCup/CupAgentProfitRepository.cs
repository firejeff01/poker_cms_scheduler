using Microsoft.EntityFrameworkCore;
using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup;
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup.Interface;
using Poker.CMS.Scheduler.Infrastructure.DTO.CupAgentProfit;
using Poker.CMS.Scheduler.Infrastructure.Entities.GameFunction;
using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup
{
    public class CupAgentProfitRepository : ICupAgentProfitRepository
    {

        private readonly TexasCupDbContext _dbContext;
        private readonly GameFuntionDbContext _gameFunctionDbContext;
        private readonly CmsDbContext _cmsDbContext;

        public CupAgentProfitRepository(TexasCupDbContext dbContext, GameFuntionDbContext gameFunctionDbContext, CmsDbContext cmsDbContext)
        {
            _dbContext = dbContext;
            _gameFunctionDbContext = gameFunctionDbContext;
            _cmsDbContext = cmsDbContext;
        }

        public async Task<List<CupStatusWithCupRuleWithCupAgentLog>> GetCupAgentDataAsync()
        {
            // 計算30分鐘前的時間
            var thirtyMinutesAgo = DateTime.Now.AddMinutes(-30);

            // 第一步：查詢 cup_status 和 cup_rule 的資料
            var cupStatusRules = await (
                from status in _dbContext._cup_status
                join rule in _dbContext._cup_rule on status.Id equals rule.Id
                where status.EndTime >= thirtyMinutesAgo && status.EndTime <= DateTime.Now
                select new
                {
                    CupId = status.Id,
                    Status = status,
                    Rule = rule,
                    TotalBuyTime = status.BuyInPpl + status.RebuyInPpl
                }
            ).AsNoTracking().ToListAsync();

            // 第二步：解析每個 cup_rule.agent_id，建立所有 (CupId, AgentId) 的基礎資料結構
            var cupAgentBaseList = new List<(int CupId, int AgentId)>();
            foreach (var item in cupStatusRules)
            {
                if (!string.IsNullOrEmpty(item.Rule.AgentId))
                {
                    var parsedAgentIds = item.Rule.AgentId
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(id => id.Trim())
                        .Where(id => int.TryParse(id, out _))
                        .Select(id => int.Parse(id));
                    
                    foreach (var agentId in parsedAgentIds)
                    {
                        cupAgentBaseList.Add((item.CupId, agentId));
                    }
                }
            }

            if (!cupAgentBaseList.Any())
            {
                return new List<CupStatusWithCupRuleWithCupAgentLog>();
            }

            // 第三步：從 _cup_agent_log 取得對應的資料（Contribution, RegisterPpl, TotalGold, TotalTicket）
            var cupIds = cupAgentBaseList.Select(x => x.CupId).Distinct().ToList();
            var agentIds = cupAgentBaseList.Select(x => x.AgentId).Distinct().ToList();
            
            var cupAgentLogs = await (
                from log in _dbContext._cup_agent_log
                where cupIds.Contains(log.CupId) && agentIds.Contains(log.AgentId)
                select new
                {
                    log.CupId,
                    log.AgentId,
                    log.ContributionRatio,
                    log.RegisterPpl,
                    log.TotalBuyTime,
                    log.TotalRebuyTime,
                    log.TotalGold,
                    log.TotalTicket
                }
            ).AsNoTracking().ToListAsync();

            // 建立字典方便快速查詢
            var cupAgentLogDict = cupAgentLogs.ToDictionary(
                x => (x.CupId, x.AgentId),
                x => new
                {
                    x.ContributionRatio,
                    x.RegisterPpl,
                    x.TotalBuyTime,
                    x.TotalRebuyTime,
                    x.TotalGold,
                    x.TotalTicket
                }
            );

            // 第四步：從 cup_agent 取得對應的資料（GaGoldSplit, AgentGoldSplit, GameGoldSplit）
            var cupAgents = await (
                from ca in _cmsDbContext.cup_agent
                where cupIds.Contains(ca.CupId) && agentIds.Contains(ca.AgentId)
                select new
                {
                    ca.CupId,
                    ca.AgentId,
                    ca.GaGoldSplit,
                    ca.AgentGoldSplit,
                    ca.GameGoldSplit
                }
            ).AsNoTracking().ToListAsync();

            // 建立字典方便快速查詢
            var cupAgentDict = cupAgents.ToDictionary(
                x => (x.CupId, x.AgentId),
                x => new
                {
                    x.GaGoldSplit,
                    x.AgentGoldSplit,
                    x.GameGoldSplit
                }
            );

            // 第五步：組合成最終結果
            var results = new List<CupStatusWithCupRuleWithCupAgentLog>();
            foreach (var (cupId, agentId) in cupAgentBaseList)
            {
                var statusRule = cupStatusRules.FirstOrDefault(x => x.CupId == cupId);
                if (statusRule == null) continue;

                var status = statusRule.Status;
                var rule = statusRule.Rule;

                // 從 _cup_agent_log 取得資料，如果沒有就給 0
                var agentLogKey = (cupId, agentId);
                var agentLog = cupAgentLogDict.TryGetValue(agentLogKey, out var log) ? log : null;

                // 從 cup_agent 取得資料，如果沒有就給 0
                var cupAgent = cupAgentDict.TryGetValue(agentLogKey, out var ca) ? ca : null;

                results.Add(new CupStatusWithCupRuleWithCupAgentLog
                {
                    Id = cupId,
                    AgentId = agentId,
                    StartTime = rule.StartTime,
                    EventTime = rule.EventTime,
                    EndTime = status.EndTime,
                    Status = status.Status,
                    Name = rule.LangP ?? string.Empty,
                    Type = rule.Type,
                    ServerId = rule.ServerId,
                    MaxSeat = (int?)rule.MaxSeat ?? 0,
                    RegisterGold = (long?)rule.RegisterGold ?? 0,
                    JoinPpl = agentLog != null ? (int?)agentLog.RegisterPpl ?? 0 : 0,
                    AllPlayer = (int?)status.AllPlayer ?? 0,
                    BuyInPpl = agentLog != null ? agentLog.TotalBuyTime : 0,
                    TotalBuyInPpl = ((int?)status.BuyInPpl ?? 0) + ((int?)status.RebuyInPpl ?? 0),
                    RebuyInPpl = agentLog != null ? agentLog.TotalRebuyTime : 0,
                    Contribution = agentLog != null ? (long?)agentLog.ContributionRatio ?? 0 : 0,
                    TotalBuyGold = rule.RegisterGold * (status.BuyInPpl + status.RebuyInPpl),
                    TotalGold = agentLog != null ? (long?)agentLog.TotalGold ?? 0 : 0,
                    TotalBonus = 0,
                    MinBonus = (long?)rule.MinBonus ?? 0,
                    PrizePoolRake = 10000 - ((long?)rule.Rake ?? 0) - ((long?)rule.RakeRake ?? 0),
                    Rake = (long?)rule.Rake ?? 0,
                    RakeRake = (long?)rule.RakeRake ?? 0,
                    BonusRake = (long?)rule.BonusRake ?? 0,
                    GameGoldSplit = cupAgent != null ? cupAgent.GameGoldSplit : 0,
                    GaGoldSplit = cupAgent != null ? cupAgent.GaGoldSplit : 0,
                    GoldSplit = cupAgent != null ? cupAgent.AgentGoldSplit : 0,
                    AgentIncome = 0,
                    GameDevIncome = 0
                });
            }

            return results;
        }

        public async Task<List<AgentList>> GetAgentDataAsync()
        { 
            return await _gameFunctionDbContext._agent_list
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
