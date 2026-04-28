using ASC.Business.Interfaces;
using ASC.Model.Models;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace ASC.Business
{
    public class MasterDataCacheOperations : IMasterDataCacheOperations
    {
        private const string CacheKey = "MasterDataCache";

        private readonly IDistributedCache _distributedCache;
        private readonly IMasterDataOperations _masterDataOperations;

        public MasterDataCacheOperations(IDistributedCache distributedCache, IMasterDataOperations masterDataOperations)
        {
            _distributedCache = distributedCache;
            _masterDataOperations = masterDataOperations;
        }

        public async Task CreateMasterDataCacheAsync()
        {
            var keys = await _masterDataOperations.GetMasterDataKeysAsync();
            var values = new List<MasterDataValue>();
            foreach (var key in keys.Where(k => k.IsActive))
            {
                var partitionValues = await _masterDataOperations.GetMasterDataValuesAsync(key.Name);
                if (partitionValues != null)
                {
                    values.AddRange(partitionValues);
                }
            }

            var cache = new MasterDataCache
            {
                MasterDataKeys = keys,
                MasterDataValues = values
            };

            var serialized = JsonConvert.SerializeObject(cache);
            await _distributedCache.SetStringAsync(CacheKey, serialized);
        }

        public async Task<MasterDataCache> GetMasterDataCacheAsync()
        {
            var cached = await _distributedCache.GetStringAsync(CacheKey);
            if (string.IsNullOrEmpty(cached))
            {
                await CreateMasterDataCacheAsync();
                cached = await _distributedCache.GetStringAsync(CacheKey);
            }

            return JsonConvert.DeserializeObject<MasterDataCache>(cached!) ?? new MasterDataCache();
        }

        public async Task<List<MasterDataKey>> GetMasterDataKeysAsync()
        {
            var cache = await GetMasterDataCacheAsync();
            return cache.MasterDataKeys;
        }

        public async Task<List<MasterDataValue>> GetMasterDataValuesAsync(string partitionKey)
        {
            var cache = await GetMasterDataCacheAsync();
            return cache.MasterDataValues
                .Where(v => v.PartitionKey == partitionKey && v.IsActive)
                .ToList();
        }
    }
}
