using MongoDB.Bson.Serialization.Attributes;
using Poker.CMS.Common.Enums;

namespace Poker.CMS.Scheduler.Infrastructure.DTO.CupPlayerProfit
{
    public sealed class CupPlayerProfit
    {
        /// <summary>
        /// 賽事編號
        /// </summary>
        public int CupRuleId { get; set; }
        /// <summary>
        /// 代理商ID
        /// </summary>
        public int AgentId { get; set; }
        /// <summary>
        /// 代理商名稱
        /// </summary>
        public string AgentName { get; set; } = "";
        /// <summary>
        /// 玩家ID
        /// </summary>
        public long Uid { get; set; }
        /// <summary>
        /// 代理商玩家編號
        /// </summary>
        public string Account { get; set; }
        /// <summary>
        /// 暱稱
        /// </summary>
        public string Nickname { get; set; }
        /// <summary>
        /// 錦標賽名稱
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 賽事類別
        /// </summary>
        public CupType Type { get; set; }
        /// <summary>
        /// 玩法
        /// </summary>
        public CupServerId ServerId { get; set; }
        /// <summary>
        /// 錦標賽開始時間
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 錦標賽結束時間
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 每桌人數
        /// </summary>
        public int MaxSeat { get; set; }
        /// <summary>
        /// 保底
        /// </summary>
        public long MinBonus { get; set; }
        /// <summary>
        /// 買入(報名費)
        /// </summary>
        public long RegisterGold { get; set; }
        /// <summary>
        /// 門票
        /// </summary>
        public int Ticket { get; set; }

        /// <summary>
        /// 買入次數
        /// </summary>
        public int BuyTime { get; set; }
        /// <summary>
        /// 門票張數
        /// </summary>
        public int TicketNum { get; set; }
        /// <summary>
        /// 總買入(報名費)
        /// </summary>
        public long BuyGold { get; set; }
        /// <summary>
        /// 手牌數
        /// </summary>
        public int AllRound { get; set; }
        /// <summary>
        /// 獎金
        /// </summary>
        public long BonusGold { get; set; }
        /// <summary>
        /// 盈虧
        /// </summary>
        public long PlayerProfit { get; set; }
    }
}

