using System.ComponentModel.DataAnnotations;

namespace AppointmentPlatform.API.DTOs.ServiceCategory.Requests
{
    public class CreateServiceCategoryRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}