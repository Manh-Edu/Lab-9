using System.ComponentModel.DataAnnotations;

namespace ASC.Web.Areas.Configuration.Models
{
    public class MasterDataValueViewModel
    {
        public string? PartitionKey { get; set; }
        public string? RowKey { get; set; }
        [Required]
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool IsEdit { get; set; }
    }
}
