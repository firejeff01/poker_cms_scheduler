using Poker.CMS.Scheduler.Infrastructure.Entities.PokerCmsV2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poker.CMS.Scheduler.Infrastructure.Repositories.PokerCmsV2.Interface
{
    public interface IRiskEventRepository
    {
        Task InsertAsync(List<RiskEvent> entity);
    }
}
