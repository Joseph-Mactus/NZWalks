using System.ComponentModel.DataAnnotations;

namespace TestApp.Models.DTO
{
    public class AddRegionDTO
    {
        [Required]
        [MinLength(3, ErrorMessage = "Code must be at least 3 characters long")]
        [MaxLength(4, ErrorMessage = "Code must be no more than 4 characters long")]
        public string Code { get; set; }
        [Required]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters long")]
        [MaxLength(100, ErrorMessage = "Name must be no more than 100 characters long")]
        public string Name { get; set; }
        public string? ImgUrl { get; set; }
    }
}
