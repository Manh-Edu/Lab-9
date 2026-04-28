using System.Linq.Expressions;
using ASC.Model.Models;

namespace ASC.Business.Interfaces
{
    public interface IServiceRequestOperations
    {
        Task<ServiceRequest> CreateServiceRequestAsync(ServiceRequest serviceRequest);
        Task<ServiceRequest> GetServiceRequestAsync(string partitionKey, string rowKey);
        Task<bool> UpdateServiceRequestAsync(ServiceRequest serviceRequest);
        Task<IEnumerable<ServiceRequest>> GetServiceRequestsByQuery(Expression<Func<ServiceRequest, bool>> filter);
        Task<IEnumerable<ServiceRequest>> GetAllServiceRequestsAsync();
    }
}
