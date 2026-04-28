using ASC.Model.Models;

namespace ASC.Web.Areas.ServiceRequests.Models
{
    public class DashboardViewModel
    {
        public List<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
        public string? StatusFilter { get; set; }
        public List<string> AvailableStatuses { get; set; } = new List<string>
        {
            "All", "New", "InProgress", "Complete", "Cancelled"
        };
        public string? CurrentRole { get; set; }
        public List<string> AvailableEngineers { get; set; } = new List<string>();
    }
}
