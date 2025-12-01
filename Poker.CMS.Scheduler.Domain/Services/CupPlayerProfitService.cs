using Poker.CMS.Scheduler.Domain.Services.Interface;
using Poker.CMS.Scheduler.Infrastructure.DTO.CupPlayerProfit;
using Poker.CMS.Scheduler.Infrastructure.Entities.GameFunction;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using System.Text.Json;
using ICupPlayerProfitRepository = Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup.Interface.ICupPlayerProfitRepository;
using MongoDbICupPlayerProfitRepository = Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface.ICupPlayerProfitRepository;

namespace Poker.CMS.Scheduler.Domain.Services
{
	public class CupPlayerProfitService : ICupPlayerProfitService
	{
		private readonly ICupPlayerProfitRepository _cupPlayerProfitRepository;
		private readonly MongoDbICupPlayerProfitRepository _mongoCupPlayerProfitRepository;

		public CupPlayerProfitService(
			ICupPlayerProfitRepository cupPlayerProfitRepository,
			MongoDbICupPlayerProfitRepository mongoCupPlayerProfitRepository)
		{
			_cupPlayerProfitRepository = cupPlayerProfitRepository;
			_mongoCupPlayerProfitRepository = mongoCupPlayerProfitRepository;
		}

		public async Task GetCupPlayerDataAsync()
		{
			var cupPlayerDatas = await _cupPlayerProfitRepository.GetCupPlayerDataAsync();
			var agentListDatas = await _cupPlayerProfitRepository.GetAgentDataAsync();

			var data = ConvertCupPlayerProfit(cupPlayerDatas, agentListDatas);

			await SaveToMongoDbAsync(data);
		}

		private async Task SaveToMongoDbAsync(List<Infrastructure.DTO.CupPlayerProfit.CupPlayerProfit> cupPlayerProfits)
		{
			if (!cupPlayerProfits.Any())
				return;

			var mongoEntities = cupPlayerProfits.Select(ConvertToMongoEntity).ToList();
			await _mongoCupPlayerProfitRepository.InsertManyAsync(mongoEntities);
		}

		private Infrastructure.Entities.MongoDB.CupPlayerProfit ConvertToMongoEntity(Infrastructure.DTO.CupPlayerProfit.CupPlayerProfit dto)
		{
			return new Infrastructure.Entities.MongoDB.CupPlayerProfit
			{
				CupRuleId = dto.CupRuleId,
				AgentId = dto.AgentId,
				AgentName = dto.AgentName,
				Uid = dto.Uid,
				Account = dto.Account,
				Nickname = dto.Nickname,
				Name = dto.Name,
				Type = dto.Type,
				ServerId = dto.ServerId,
				StartTime = dto.StartTime,
				EndTime = dto.EndTime,
                MaxSeat = dto.MaxSeat,
				MinBonus = dto.MinBonus,
				RegisterGold = dto.RegisterGold,
				Ticket = dto.Ticket,
				BuyTime = dto.BuyTime,
				TicketNum = dto.TicketNum,
				BuyGold = dto.BuyGold,
				AllRound = dto.AllRound,
				BonusGold = dto.BonusGold,
				PlayerProfit = dto.PlayerProfit
			};
		}

		private List<Infrastructure.DTO.CupPlayerProfit.CupPlayerProfit> ConvertCupPlayerProfit(List<CupStatusWithCupRuleWithPlayerData> cupPlayerDatas, List<AgentList> agentListDatas)
		{
			var result = new List<Infrastructure.DTO.CupPlayerProfit.CupPlayerProfit>();

			var agentNameDict = agentListDatas.ToDictionary(x => x.Id, x => x.CompanyName ?? "");

			foreach (var cupData in cupPlayerDatas)
			{
				if (string.IsNullOrEmpty(cupData.Name))
					continue;

				string cupName = ExtractEnglishName(cupData.Name);

				var dto = new Infrastructure.DTO.CupPlayerProfit.CupPlayerProfit
				{
					CupRuleId = cupData.Id,
					AgentId = cupData.AgentId,
					AgentName = agentNameDict.ContainsKey(cupData.AgentId) ? agentNameDict[cupData.AgentId] : "",
					Uid = cupData.Uid,
					Account = cupData.Account,
					Nickname = cupData.Nickname,
					Name = cupName,
					Type = cupData.Type,
					ServerId = cupData.ServerId,
					StartTime = cupData.StartTime,
					EndTime = cupData.EndTime,
                    MaxSeat = cupData.MaxSeat,
					MinBonus = cupData.MinBonus,
					RegisterGold = cupData.RegisterGold,
					Ticket = cupData.Ticket,
					BuyTime = cupData.BuyTime,
					TicketNum = cupData.TicketNumber,
					BuyGold = cupData.BuyGold,
					AllRound = cupData.AllRound,
					BonusGold = cupData.BonusGold,
					PlayerProfit = cupData.BonusGold - cupData.BuyGold
                };

				result.Add(dto);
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
			}

			return "";
		}
	}
}


