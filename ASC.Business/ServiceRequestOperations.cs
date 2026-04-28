using System.Linq.Expressions;
using ASC.Business.Interfaces;
using ASC.DataAccess;
using ASC.Model.Models;

namespace ASC.Business
{
    public class ServiceRequestOperations : IServiceRequestOperations
    {
        private readonly IUnitOfWork _unitOfWork;

        public ServiceRequestOperations(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceRequest> CreateServiceRequestAsync(ServiceRequest serviceRequest)
        {
            await _unitOfWork.Repository<ServiceRequest>().AddAsync(serviceRequest);
            _unitOfWork.CommitTransaction();
            return serviceRequest;
        }

        public async Task<ServiceRequest> GetServiceRequestAsync(string partitionKey, string rowKey)
        {
            return await _unitOfWork.Repository<ServiceRequest>().FindAsync(partitionKey, rowKey);
        }

        public async Task<bool> UpdateServiceRequestAsync(ServiceRequest serviceRequest)
        {
            var existing = await _unitOfWork.Repository<ServiceRequest>()
                .FindAsync(serviceRequest.PartitionKey, serviceRequest.RowKey);
            if (existing == null) return false;

            existing.VehicleName = serviceRequest.VehicleName;
            existing.VehicleType = serviceRequest.VehicleType;
            existing.Status = serviceRequest.Status;
            existing.RequestedServices = serviceRequest.RequestedServices;
            existing.RequestedDate = serviceRequest.RequestedDate;
            existing.CompletedDate = serviceRequest.CompletedDate;
            existing.ServiceEngineer = serviceRequest.ServiceEngineer;
            existing.UpdatedDate = DateTime.UtcNow;
            existing.UpdatedBy = serviceRequest.UpdatedBy;

            _unitOfWork.Repository<ServiceRequest>().Update(existing);
            return _unitOfWork.CommitTransaction() > 0;
        }

        public async Task<IEnumerable<ServiceRequest>> GetServiceRequestsByQuery(Expression<Func<ServiceRequest, bool>> filter)
        {
            return await _unitOfWork.Repository<ServiceRequest>().FindAllByQuery(filter);
        }

        public async Task<IEnumerable<ServiceRequest>> GetAllServiceRequestsAsync()
        {
            return await _unitOfWork.Repository<ServiceRequest>().FindAllAsync();
        }
    }
}
