using Microsoft.EntityFrameworkCore;
using Poker.CMS.Scheduler.Infrastructure.DbContexts;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup;
using Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup.Interface;
using Poker.CMS.Scheduler.Infrastructure.DTO.CupPlayerProfit;
using Poker.CMS.Scheduler.Infrastructure.Entities.GameFunction;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup
{
    public class CupPlayerProfitRepository : ICupPlayerProfitRepository
    {

        private readonly TexasCupDbContext _dbContext;
        private readonly GameFuntionDbContext _gameFunctionDbContext;

        public CupPlayerProfitRepository(TexasCupDbContext dbContext, GameFuntionDbContext gameFunctionDbContext)
        {
            _dbContext = dbContext;
            _gameFunctionDbContext = gameFunctionDbContext;
        }

		public async Task<List<CupStatusWithCupRuleWithPlayerData>> GetCupPlayerDataAsync()   
		{
			// 計算30分鐘前的時間
			var thirtyMinutesAgo = DateTime.Now.AddMinutes(-30);

			// 查詢 end_time 在過去30分鐘內的賽事狀態資料，並關聯賽事規則與玩家資料
			var query = from status in _dbContext._cup_status
						join rule in _dbContext._cup_rule on status.Id equals rule.Id
						join player in _dbContext._player_data on status.Id equals player.CupRuleId
						where status.EndTime >= thirtyMinutesAgo && status.EndTime <= DateTime.Now && player.DelFl == 0
						select new { status, rule, player };

			var sql = query.ToQueryString();

			// 執行查詢
			var rawResults = await query.AsNoTracking().ToListAsync();

			// 轉換為 DTO 結果
			var results = new List<CupStatusWithCupRuleWithPlayerData>();
			foreach (var item in rawResults)
			{
				results.Add(new CupStatusWithCupRuleWithPlayerData
				{
					Id = item.status.Id,
					AgentId = item.player.AgentId,
					Uid = item.player.Uid,
					Account = item.player.Account,
					Nickname = item.player.Nickname,
					Name = item.rule.LangP,
					Type = item.rule.Type,
					ServerId = item.status.ServerId,
					StartTime = item.rule.StartTime,
					EndTime = item.status.EndTime,
                    MaxSeat = item.rule.MaxSeat,
					MinBonus = item.rule.MinBonus,
					RegisterGold = item.rule.RegisterGold,
					Ticket = item.player.Tickets,
					BuyTime = item.player.BuyTime,
					TicketNumber = item.player.Tickets,
					BuyGold = item.player.BuyGold,
					AllRound = item.player.AllRound,
					BonusGold = item.player.BonusGold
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
