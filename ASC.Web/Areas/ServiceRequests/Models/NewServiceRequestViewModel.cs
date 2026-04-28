using System.ComponentModel.DataAnnotations;

namespace ASC.Web.Areas.ServiceRequests.Models
{
    public class NewServiceRequestViewModel
    {
        [Required(ErrorMessage = "Vehicle Name is required.")]
        [Display(Name = "Vehicle Name")]
        public string VehicleName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vehicle Type is required.")]
        [Display(Name = "Vehicle Type")]
        public string VehicleType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Requested Service is required.")]
        [Display(Name = "Requested Service")]
        public string RequestedServices { get; set; } = string.Empty;

        [Required(ErrorMessage = "Requested Date is required.")]
        [Display(Name = "Requested Date")]
        [DataType(DataType.Date)]
        public DateTime? RequestedDate { get; set; }

        public string? Status { get; set; }
        public string? PartitionKey { get; set; }
        public string? RowKey { get; set; }
    }
}
