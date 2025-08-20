
using System.Dynamic;

namespace CoreSystem.BL.Interfaces
{
    public interface IMarketPlaceTypeStrategy
    {
        public Task<object> GetAccountsByMarketplaceTypeId(int marketplaceTypeId,string marketplacename);
        public Task<object> GetAccountByMarketplaceTypeIdAndAccountId(int marketplaceTypeId,int accountId);
        public Task<int> CreateAccount(IDictionary<string,object> dict,int marketplaceTypeId);
        public Task<bool> UpdateAccount(IDictionary<string, object> dict, int marketplaceTypeId,int accountId);
        public Task<bool> DeleteAccount(int accountId ,int marketplacetypeId);



    }
}
