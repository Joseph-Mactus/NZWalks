using TestApp.Models.Domain;

namespace TestApp.Models.DTO
{
    public class WalkDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public double LengthInKm { get; set; }

        public string? ImgUrl { get; set; }

        public Difficulty Difficulty { set; get; }
        public Region Region { get; set; }
    }
}