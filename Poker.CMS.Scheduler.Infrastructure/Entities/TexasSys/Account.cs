using System.ComponentModel.DataAnnotations.Schema;

namespace Poker.CMS.Scheduler.Infrastructure.Entities.TexasSys
{
    public class Account
    {
        public long Uid { get; set; }
        public long ClientUid { get; set; }
        public int GaId { get; set; }
        public int AgentId { get; set; }
        public string Uid3 { get; set; }

        [Column("Account")]
        public string ClientAccount { get; set; }
        public string Nickname { get; set; }
        public string Password { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public short GmFl { get; set; }
        public string Email { get; set; }

        [Column("gold_0")]
        public long Gold0 { get; set; }

        [Column("gold_1")]
        public long Gold1 { get; set; }

        [Column("gold_2")]
        public long Gold2 { get; set; }

        [Column("gold_3")]
        public long Gold3 { get; set; }

        [Column("gold_4")]
        public long Gold4 { get; set; }

        [Column("gold_5")]
        public long Gold5 { get; set; }

        [Column("gold_6")]
        public long Gold6 { get; set; }

        [Column("gold_7")]
        public long Gold7 { get; set; }

        [Column("gold_8")]
        public long Gold8 { get; set; }

        [Column("gold_9")]
        public long Gold9 { get; set; }
        public bool IsRsir { get; set; }
        public string CountryCode { get; set; }
        public string AreaCode { get; set; }
        public string LocalPhoneNumber { get; set; }
        public bool DelFl { get; set; }
        public DateTime FreezeTime { get; set; }
        public string Ip { get; set; }
        public int HeadSd { get; set; }
        public string MachineCode { get; set; }
        public string ClientVer { get; set; }
        public DateTime LastGetFreeGoldTime { get; set; }
        public short FreeGoldCount { get; set; }
        public short ClientOs { get; set; }
        public DateTime LastLoginTime { get; set; }
        public DateTime LastLogoutTime { get; set; }
        public short RunType { get; set; }
        public string Lang { get; set; }
        public int SpecialFl { get; set; }
        public short RsirGameId { get; set; }
        public short RsirServerId { get; set; }
        public short RsirTableRule { get; set; }
        public short RsirStartHour { get; set; }
        public short RsirEndHour { get; set; }
        public short RsirWaterLevelDec { get; set; }
    }
}
