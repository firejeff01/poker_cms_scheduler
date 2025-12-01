using MongoDB.Bson;
using MongoDB.Driver;
using Poker.CMS.Scheduler.Infrastructure.Entities.MongoDB;
using Poker.CMS.Scheduler.Infrastructure.FilterDefinition.Interface;
using Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB.Interface;
using FilterDto = Poker.CMS.Scheduler.Infrastructure.DTO.RoundSeatLog.Filter;
using PlayerHighProfitDto = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerHighProfit.PlayerHighProfit;
using PlayerHighProfitFilterDto = Poker.CMS.Scheduler.Infrastructure.DTO.PlayerHighProfit.Filter;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.MongoDB
{
    public class RoundSeatLogRepository : IRoundSeatLogRepository
    {
        private readonly IMongoCollection<RoundSeatLog> _collection;
        private readonly IMongoFilterDefinition<RoundSeatLog, FilterDto> _filter;

        public RoundSeatLogRepository(
            IMongoDbRepository mongoDb,
            IMongoFilterDefinition<RoundSeatLog, FilterDto> filter)
        {
            _collection = mongoDb.GetCollection<RoundSeatLog>();
            _filter = filter;
        }

        public async Task<IEnumerable<RoundSeatLog>> GetByFilterAsync(FilterDto filter)
        {
            var filterDefinition = _filter.GetFilterDefinition(filter);

            return await _collection.Find(filterDefinition).ToListAsync();
        }

        public async Task<IEnumerable<PlayerHighProfitDto>> GetPlayerHighProfitAsync(PlayerHighProfitFilterDto filter)
        {
            var start = filter.StartDateTime;
            var end = filter.EndDateTime;

            var fraction = filter.TopFraction <= 0 ? 0.10m :
                           filter.TopFraction > 1 ? 1.00m :
                           filter.TopFraction;

            var fb = Builders<RoundSeatLog>.Filter;
            var match = fb.Gte(x => x.RoundStartTime, start) & fb.Lte(x => x.RoundStartTime, end);

            var pipeline = _collection.Aggregate()
                .Match(match)
                .Group(x => x.Uid, g => new
                {
                    Uid = g.Key,
                    Account = g.Max(d => d.Account),
                    Nickname = g.Max(d => d.Nickname),
                    Profit = g.Sum(d => d.GoldAdd),
                    StartTime = start,
                    EndTime = end
                })
                .Match(x => x.Profit > 0)
                .SortByDescending(x => x.Profit).ThenBy(x => x.Uid)
                .AppendStage<BsonDocument>(new BsonDocument("$setWindowFields", new BsonDocument
                {
                    { "sortBy", new BsonDocument { { "Profit", -1 }, { "Uid", 1 } } },
                    { "output", new BsonDocument
                        {
                            { "seq",   new BsonDocument("$documentNumber", new BsonDocument()) },
                            { "total", new BsonDocument("$count", new BsonDocument()) }
                        }
                    }
                }))
                .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                    new BsonDocument("cutoff",
                        new BsonDocument("$ceil",
                            new BsonDocument("$multiply", new BsonArray { "$total", (double)fraction })
                        ))))
                .AppendStage<BsonDocument>(new BsonDocument("$match",
                    new BsonDocument("$expr", new BsonDocument("$lte", new BsonArray { "$seq", "$cutoff" }))))

                // 投影對齊 PlayerHighProfitDto 的欄位名稱
                .Project(new BsonDocument
                {
                    { "_id", 0 },
                    { "Uid", 1 }, { "Account", 1 }, { "Nickname", 1 },
                    { "Profit", 1 }, { "StartTime", 1 }, { "EndTime", 1 }
                })
                .As<PlayerHighProfitDto>();

            return await pipeline.ToListAsync();
        }
    }
}
