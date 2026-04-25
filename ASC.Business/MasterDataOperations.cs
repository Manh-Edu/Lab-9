using ASC.Business.Interfaces;
using ASC.DataAccess;
using ASC.Model.Models;

namespace ASC.Business
{
    public class MasterDataOperations : IMasterDataOperations
    {
        private readonly IUnitOfWork _unitOfWork;

        public MasterDataOperations(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<MasterDataKey>> GetMasterDataKeysAsync()
        {
            var keys = await _unitOfWork.Repository<MasterDataKey>().FindAllAsync();
            return keys.ToList();
        }

        public async Task<List<MasterDataKey>> GetMasterDataKeysByPartitionKeyAsync(string partitionKey)
        {
            var keys = await _unitOfWork.Repository<MasterDataKey>().FindAllByPartitionKeyAsync(partitionKey);
            return keys.ToList();
        }

        public async Task<MasterDataKey> GetMasterDataKeyAsync(string partitionKey, string rowKey)
        {
            return await _unitOfWork.Repository<MasterDataKey>().FindAsync(partitionKey, rowKey);
        }

        public async Task<bool> InsertMasterDataKeyAsync(MasterDataKey masterDataKey)
        {
            await _unitOfWork.Repository<MasterDataKey>().AddAsync(masterDataKey);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<bool> UpdateMasterDataKeyAsync(MasterDataKey masterDataKey)
        {
            var existing = await _unitOfWork.Repository<MasterDataKey>()
                .FindAsync(masterDataKey.PartitionKey, masterDataKey.RowKey);
            if (existing == null) return false;

            existing.Name = masterDataKey.Name;
            existing.IsActive = masterDataKey.IsActive;
            existing.UpdatedDate = DateTime.UtcNow;
            existing.UpdatedBy = masterDataKey.UpdatedBy;

            _unitOfWork.Repository<MasterDataKey>().Update(existing);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<List<MasterDataValue>> GetMasterDataValuesAsync(string partitionKey)
        {
            var values = await _unitOfWork.Repository<MasterDataValue>().FindAllByPartitionKeyAsync(partitionKey);
            return values.ToList();
        }

        public async Task<MasterDataValue> GetMasterDataValueAsync(string partitionKey, string rowKey)
        {
            return await _unitOfWork.Repository<MasterDataValue>().FindAsync(partitionKey, rowKey);
        }

        public async Task<bool> InsertMasterDataValueAsync(MasterDataValue masterDataValue)
        {
            await _unitOfWork.Repository<MasterDataValue>().AddAsync(masterDataValue);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<bool> UpdateMasterDataValueAsync(MasterDataValue masterDataValue)
        {
            var existing = await _unitOfWork.Repository<MasterDataValue>()
                .FindAsync(masterDataValue.PartitionKey, masterDataValue.RowKey);
            if (existing == null) return false;

            existing.Name = masterDataValue.Name;
            existing.IsActive = masterDataValue.IsActive;
            existing.UpdatedDate = DateTime.UtcNow;
            existing.UpdatedBy = masterDataValue.UpdatedBy;

            _unitOfWork.Repository<MasterDataValue>().Update(existing);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<bool> DeleteMasterDataValueAsync(MasterDataValue masterDataValue)
        {
            _unitOfWork.Repository<MasterDataValue>().Delete(masterDataValue);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<bool> UploadBulkMasterData(List<MasterDataValue> masterDataValues)
        {
            foreach (var masterDataValue in masterDataValues)
            {
                await _unitOfWork.Repository<MasterDataValue>().AddAsync(masterDataValue);
            }
            return _unitOfWork.CommitTransaction() > 0;
        }
    }
}
