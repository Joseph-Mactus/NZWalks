using System.ComponentModel.DataAnnotations.Schema;

namespace TestApp.Models.Domain
{
    public class Images
    {
        public Guid Id { get; set; }
        [NotMapped]
        public IFormFile File { get; set; }
        public string FileName { get; set; }
        public string? FieDescription { get; set; }
        public String FileExtention { get; set; }
        public string FileSizeInBytes { get; set; }
        public String FilePath { get; set; }
    }
}
