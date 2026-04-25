using ASC.Model.Models;

namespace ASC.Business.Interfaces
{
    public interface IMasterDataOperations
    {
        Task<List<MasterDataKey>> GetMasterDataKeysAsync();
        Task<List<MasterDataKey>> GetMasterDataKeysByPartitionKeyAsync(string partitionKey);
        Task<MasterDataKey> GetMasterDataKeyAsync(string partitionKey, string rowKey);
        Task<bool> InsertMasterDataKeyAsync(MasterDataKey masterDataKey);
        Task<bool> UpdateMasterDataKeyAsync(MasterDataKey masterDataKey);

        Task<List<MasterDataValue>> GetMasterDataValuesAsync(string partitionKey);
        Task<MasterDataValue> GetMasterDataValueAsync(string partitionKey, string rowKey);
        Task<bool> InsertMasterDataValueAsync(MasterDataValue masterDataValue);
        Task<bool> UpdateMasterDataValueAsync(MasterDataValue masterDataValue);
        //Task<bool> UploadBulkMasterData(List<MasterDataValue> masterDataValues);
        Task<bool> DeleteMasterDataValueAsync(MasterDataValue masterDataValue);
    }
}
