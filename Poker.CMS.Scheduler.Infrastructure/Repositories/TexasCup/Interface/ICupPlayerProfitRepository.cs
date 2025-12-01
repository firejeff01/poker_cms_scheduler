using Poker.CMS.Scheduler.Infrastructure.DTO.CupPlayerProfit;
using Poker.CMS.Scheduler.Infrastructure.Entities.GameFunction;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup.Interface
{
    public interface ICupPlayerProfitRepository
    {
        Task<List<CupStatusWithCupRuleWithPlayerData>> GetCupPlayerDataAsync();
        Task<List<AgentList>> GetAgentDataAsync();
    }
}
