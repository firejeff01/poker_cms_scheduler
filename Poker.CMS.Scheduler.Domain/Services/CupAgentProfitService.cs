using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.DTO.CupAgentProfit;
using Poker.CMS.Scheduler.Infrastructure.Entities.GameFunction;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using MongoDB.Driver;
using System.Text.Json;
using ICupAgentProfitRepository = Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup.Interface.ICupAgentProfitRepository;
using MongoDbICupAgentProfitRepository = Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface.ICupAgentProfitRepository;

namespace Poker.CMS.Scheduler.Domain.Services
{
    public class CupAgentProfitService : ICupAgentProfitService
    {
        private readonly ICupAgentProfitRepository _cupAgentProfitRepository;
        private readonly MongoDbICupAgentProfitRepository _mongoCupAgentProfitRepository;

        public CupAgentProfitService(
            ICupAgentProfitRepository cupAgentProfitRepository,
            MongoDbICupAgentProfitRepository mongoCupAgentProfitRepository)
        {
            _cupAgentProfitRepository = cupAgentProfitRepository;
            _mongoCupAgentProfitRepository = mongoCupAgentProfitRepository;
        }

        public async Task GetCupAgentDataAsync()
        {
            var cupAgentDatas = await _cupAgentProfitRepository.GetCupAgentDataAsync();
            var agentListDatas = await _cupAgentProfitRepository.GetAgentDataAsync();

            var data = ConverterCupAgentProfit(cupAgentDatas, agentListDatas);

            // 將資料寫入 MongoDB
            await SaveToMongoDbAsync(data);
        }

        private async Task SaveToMongoDbAsync(List<Infrastructure.DTO.CupAgentProfit.CupAgentProfit> cupAgentProfits)
        {
            if (!cupAgentProfits.Any())
                return;

            // 轉換為 MongoDB Entity
            var mongoEntities = cupAgentProfits.Select(ConvertToMongoEntity).ToList();

            // 使用 InsertManyAsync 插入資料
            await _mongoCupAgentProfitRepository.InsertManyAsync(mongoEntities);
        }

        private Infrastructure.Entities.MongoDB.CupAgentProfit ConvertToMongoEntity(Infrastructure.DTO.CupAgentProfit.CupAgentProfit dto)
        {
            return new Infrastructure.Entities.MongoDB.CupAgentProfit
            {
                CupRuleId = dto.CupRuleId,
                AgentId = dto.AgentId,
                AgentName = dto.AgentName,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Status = dto.Status,
                Name = dto.Name,
                Type = dto.Type,
                ServerId = dto.ServerId,
                MaxSeat = dto.MaxSeat,
                UnbrokenFl = dto.UnbrokenFl,
                RegisterGold = dto.RegisterGold,
                JoinPpl = dto.JoinPpl,
                AllPlayer = dto.AllPlayer,
                BuyInPpl = dto.BuyInPpl,
                TotalBuyInPpl = dto.TotalBuyInPpl,
                RebuyInPpl = dto.RebuyInPpl,
                Contribution = dto.Contribution,
                TotalBuyGold = dto.TotalBuyGold,
                TotalGold = dto.TotalGold,
                TotalBonus = dto.TotalBonus,
                TotalActualBonus = dto.TotalActualBonus,
                MinBonus = dto.MinBonus,
                PrizePoolRake = dto.PrizePoolRake,
                Rake = dto.Rake,
                RakeRake = dto.RakeRake,
				RakeRakeAmount = dto.RakeRakeAmount,
                BonusRake = dto.BonusRake,
                BonusAmount = dto.BonusAmount,
				ServiceAmount = dto.ServiceAmount,
				DistributableBonus = dto.DistributableBonus,
				AllocationTotalPurchaseAmount = dto.AllocationTotalPurchaseAmount,
                GoldSplit = dto.GoldSplit,
                GaGoldSplit = dto.GaGoldSplit,
                GameGoldSplit = dto.GameGoldSplit,
                GameDevIncome = dto.GameDevIncome,
                GaIncome = dto.GaInCome,
                AgentPayout = dto.AgentPayout,
                AgentIncome = dto.AgentIncome,
                AgentActualBonus = dto.AgentActualBonus,
                TotalGameDevIncome = dto.TotalGameDevIncome
            };
        }

        private List<Infrastructure.DTO.CupAgentProfit.CupAgentProfit> ConverterCupAgentProfit(List<CupStatusWithCupRuleWithCupAgentLog> cupAgentDatas, List<AgentList> agentListDatas)
        {
            var result = new List<Infrastructure.DTO.CupAgentProfit.CupAgentProfit>();
            
            // 建立代理商ID到CompanyName和GoldSplit的對應字典
            var agentNameDict = agentListDatas.ToDictionary(x => x.Id, x => x.CompanyName ?? "");

            foreach (var cupData in cupAgentDatas)
            {
                // 檢查必要資料
                if (string.IsNullOrEmpty(cupData.Name))
                    continue;

                // 解析 Name 欄位的 JSON 字串，提取英文的 NAME_p
                string cupName = ExtractEnglishName(cupData.Name);



                var goldSplit = cupData.GoldSplit;
                var gaGoldSplit = cupData.GaGoldSplit;
                var gameGoldSplit = cupData.GameGoldSplit;

                // 使用 decimal 進行比例計算，避免整數除法歸零
                var prizePoolRate = cupData.PrizePoolRake / 10000m;
				var rakeRate = cupData.Rake / 10000m;
				var rakeRakeRate = cupData.RakeRake / 10000m;
				var bonusRate = cupData.BonusRake / 10000m;
				var goldSplitRate = goldSplit / 10000m;
                decimal contribution = cupData.BuyInPpl > 0 && cupData.TotalBuyInPpl > 0 ? (decimal)cupData.BuyInPpl / cupData.TotalBuyInPpl : 0m;
                var minBonus = cupData.MinBonus;
                var gaGoldSplitRate = gaGoldSplit / 10000m;
                var gameGoldSplitRate = gameGoldSplit / 10000m;

                //破保狀態
                bool unBrokenStatus = (cupData.TotalBuyGold * prizePoolRate) - cupData.MinBonus >= 0 ? true : false;

                //代理商獎金池
                long totalBonus = unBrokenStatus ?  (long)Math.Round(cupData.TotalGold * prizePoolRate, MidpointRounding.AwayFromZero) : (long)Math.Round(cupData.MinBonus * contribution * prizePoolRate, MidpointRounding.AwayFromZero);
                //代理商獎金池實發
                long totalActualBonus = unBrokenStatus ? (long)Math.Round(totalBonus * (1 - bonusRate), MidpointRounding.AwayFromZero) : (long)(totalBonus * (1 - bonusRate));
                //代理商盤口費
                long rakeRakeAmount = cupData.TotalGold >= cupData.MinBonus * contribution ? (long)(cupData.TotalGold * rakeRakeRate) : (long)((cupData.MinBonus * contribution) * rakeRakeRate);
                //代理商促銷費
                long bonusAmount =  cupData.TotalGold >= cupData.MinBonus * contribution ? (long)(cupData.TotalGold * prizePoolRate * bonusRate) : (long)(cupData.MinBonus * contribution * bonusRate);
                //代理商服務費
				long serviceAmount = (long)Math.Round(cupData.RegisterGold * (rakeRate + rakeRakeRate), MidpointRounding.AwayFromZero);
                //代理商可分配獎金]
				long distributableBonus = totalBonus - bonusAmount;
                //代理商分配總購買金額
                long allocationTotalPurchaseAmount = totalBonus + serviceAmount;
                //代理商收益
				long agentIncome = cupData.TotalGold >= (cupData.MinBonus * contribution) ? (long)Math.Round(cupData.TotalGold * rakeRate * goldSplitRate, MidpointRounding.AwayFromZero) : cupData.TotalGold;
                //總代理商收益
                long gaInCome = cupData.TotalGold >= (cupData.MinBonus * contribution) ? (long)((cupData.TotalGold * rakeRate) * gaGoldSplitRate) : (long)((cupData.MinBonus * contribution * rakeRate) * gaGoldSplit / 10000m);
                //遊戲商分成收益
                long gameDevIncome = cupData.TotalGold >= (cupData.MinBonus * contribution) ? (long)(cupData.TotalGold * rakeRate * gameGoldSplitRate) : (long)(cupData.MinBonus * contribution * rakeRate * gameGoldSplitRate);
                //遊戲商總收益
                long totalGameDevIncome = rakeRakeAmount + bonusAmount + gameDevIncome;
                //代理商支出
                var agentPayout = cupData.TotalGold - cupData.MinBonus * contribution >= 0 ? 0 : 0 - (long)(cupData.MinBonus * contribution + rakeRakeAmount + gameDevIncome + gaInCome);

                var cupAgentProfit = new Infrastructure.DTO.CupAgentProfit.CupAgentProfit
				{
					CupRuleId = cupData.Id,
					AgentId = cupData.AgentId,
					AgentName = agentNameDict.ContainsKey(cupData.AgentId) ? agentNameDict[cupData.AgentId] : "",
					StartTime = cupData.EventTime,
					EndTime = cupData.EndTime,
					Status = cupData.Status,
					Name = cupName,
					Type = cupData.Type,
					ServerId = cupData.ServerId,
					MaxSeat = cupData.MaxSeat,
                    UnbrokenFl = cupData.TotalBuyGold > cupData.MinBonus ? true : false,
					RegisterGold = cupData.RegisterGold,
					JoinPpl = cupData.JoinPpl,
					AllPlayer = cupData.AllPlayer,
					BuyInPpl = cupData.JoinPpl > 0 ? cupData.BuyInPpl : 0,
					TotalBuyInPpl = cupData.TotalBuyInPpl,
					RebuyInPpl = cupData.JoinPpl > 0 && cupData.RegisterGold > 0 ? (int)((cupData.TotalGold - (cupData.JoinPpl * cupData.RegisterGold)) / cupData.RegisterGold) : cupData.BuyInPpl - cupData.JoinPpl,
					Contribution = (long)Math.Floor(contribution * 10000m),
                    TotalBuyGold = cupData.TotalBuyGold,
					TotalGold = cupData.TotalGold,
					TotalBonus = cupData.JoinPpl > 0 ? totalBonus : 0,
                    TotalActualBonus = cupData.JoinPpl > 0 ? totalActualBonus : 0,
					MinBonus = minBonus,
					PrizePoolRake = cupData.PrizePoolRake,
					Rake = cupData.Rake,
					RakeRake = cupData.RakeRake,
					RakeRakeAmount = cupData.JoinPpl > 0 ? rakeRakeAmount : 0,
					BonusRake = cupData.BonusRake,
					BonusAmount = cupData.JoinPpl > 0 ? bonusAmount : 0,
					ServiceAmount = cupData.JoinPpl > 0 ? serviceAmount : 0,
					DistributableBonus = cupData.JoinPpl > 0 ? distributableBonus : 0,
					AllocationTotalPurchaseAmount = cupData.JoinPpl > 0 ? allocationTotalPurchaseAmount : 0,
					GoldSplit = goldSplit,
                    GaGoldSplit = gaGoldSplit,
                    GameGoldSplit = gameGoldSplit,
                    GameDevIncome = cupData.JoinPpl > 0 ? gameDevIncome : 0,
                    GaInCome = cupData.JoinPpl > 0 ? gaInCome : 0,
                    AgentPayout = cupData.JoinPpl > 0 ? agentPayout : 0,
					AgentIncome = cupData.JoinPpl > 0 ? agentIncome : 0,
                    AgentActualBonus = cupData.JoinPpl > 0 ? agentIncome + agentPayout : 0,
                    TotalGameDevIncome = cupData.JoinPpl > 0 ? totalGameDevIncome : 0
                };
                
                result.Add(cupAgentProfit);
            }
            
            return result;
        }

        private string ExtractEnglishName(string jsonString)
        {
            try
            {
                using var document = JsonDocument.Parse(jsonString);
                if (document.RootElement.TryGetProperty("en", out var enElement))
                {
                    if (enElement.TryGetProperty("NAME_p", out var nameElement))
                    {
                        return nameElement.GetString() ?? "";
                    }
                }
            }
            catch (JsonException)
            {
                // 如果 JSON 解析失敗，返回空字串
            }
            
            return "";
        }

        private List<AgentData> ParseAgentData(string agentDataString)
        {
            var result = new List<AgentData>();
            
            if (string.IsNullOrEmpty(agentDataString))
                return result;

            var values = agentDataString.Split(',');
            
            // 每三個值為一組：agent_id, 貢獻值, 貢獻比例
            for (int i = 0; i < values.Length; i += 3)
            {
                if (i + 2 < values.Length)
                {
                    if (int.TryParse(values[i], out int agentId) &&
                        long.TryParse(values[i + 1], out long contribution) &&
                        long.TryParse(values[i + 2], out long contributionRatio))
                    {
                        result.Add(new AgentData
                        {
                            AgentId = agentId,
                            Contribution = contribution,
                            ContributionRatio = contributionRatio
                        });
                    }
                }
            }
            
            return result;
        }

        private class AgentData
        {
            public int AgentId { get; set; }
            public long Contribution { get; set; }
            public long ContributionRatio { get; set; }
        }
    }
}