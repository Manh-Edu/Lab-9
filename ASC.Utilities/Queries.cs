using System.Linq.Expressions;
using ASC.Model.Models;

namespace ASC.Utilities
{
    public static class Queries
    {
        public static Expression<Func<ServiceRequest, bool>> AdminQuery(string status)
        {
            // Admin sees everything; optionally filter by status
            if (string.IsNullOrEmpty(status) || status == "All")
            {
                return PredicateBuilder.True<ServiceRequest>();
            }
            return sr => sr.Status == status;
        }

        public static Expression<Func<ServiceRequest, bool>> CustomerQuery(string email, string status)
        {
            Expression<Func<ServiceRequest, bool>> predicate = sr => sr.PartitionKey == email;
            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                predicate = predicate.And(sr => sr.Status == status);
            }
            return predicate;
        }

        public static Expression<Func<ServiceRequest, bool>> EngineerQuery(string email, string status)
        {
            // Engineer sees requests assigned to him OR not yet assigned (status New)
            Expression<Func<ServiceRequest, bool>> predicate;
            if (string.IsNullOrEmpty(status) || status == "All")
            {
                predicate = sr => sr.ServiceEngineer == email || sr.Status == "New";
            }
            else if (status == "New")
            {
                predicate = sr => sr.Status == "New";
            }
            else
            {
                predicate = sr => sr.ServiceEngineer == email && sr.Status == status;
            }
            return predicate;
        }
    }
}
