using Poker.CMS.Scheduler.Infrastructure.DTO.CupAgentProfit;
using Poker.CMS.Scheduler.Infrastructure.Entities.GameFunction;
using Poker.CMS.Scheduler.Infrastructure.Entities.TexasCup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.TexasCup.Interface
{
    public interface ICupAgentProfitRepository
    {
        Task<List<CupStatusWithCupRuleWithCupAgentLog>> GetCupAgentDataAsync();
        Task<List<AgentList>> GetAgentDataAsync();
    }
}
