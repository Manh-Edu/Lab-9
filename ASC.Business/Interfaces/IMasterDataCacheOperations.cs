using ASC.Model.Models;

namespace ASC.Business.Interfaces
{
    public interface IMasterDataCacheOperations
    {
        Task CreateMasterDataCacheAsync();
        Task<MasterDataCache> GetMasterDataCacheAsync();
        Task<List<MasterDataKey>> GetMasterDataKeysAsync();
        Task<List<MasterDataValue>> GetMasterDataValuesAsync(string partitionKey);
    }
}
