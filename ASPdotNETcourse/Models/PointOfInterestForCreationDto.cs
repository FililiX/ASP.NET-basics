using System.ComponentModel.DataAnnotations;

namespace ASPdotNETcourse.Models
{
    public class PointOfInterestForCreationDto
    {
        [Required]
        [MaxLength(64)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(128)]
        public string? Description { get; set; }
    }
}
