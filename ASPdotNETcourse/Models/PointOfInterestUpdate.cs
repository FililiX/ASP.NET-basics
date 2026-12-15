using System.ComponentModel.DataAnnotations;

namespace ASPdotNETcourse.Models
{
    public class PointOfInterestUpdate
    {
        [Required]
        [MaxLength(64)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(128)]
        public string? Description { get; set; }
    }
}
