using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.BL.Interfaces
{
    public interface IMarketplaceAccountStrategyFactory
    {
       public IMarketPlaceTypeStrategy? GetStrategy(string marketplaceName);
    }
}
