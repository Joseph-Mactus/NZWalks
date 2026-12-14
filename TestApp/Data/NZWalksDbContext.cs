using Microsoft.EntityFrameworkCore;
using TestApp.Models.Domain;

namespace TestApp.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> options) : base(options)
        {

        }
        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Images> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Walk>()
    .Property(w => w.Id)
    .HasDefaultValueSql("NEWID()");
            var difficulties = new List<Difficulty>()
            {
                new Difficulty
                {
                    Id=Guid.Parse("66246dcf-3f31-4081-920b-9d96771436d7"),
                    Name="Easy"
                },
                new Difficulty
                {
                    Id=Guid.Parse("9cc67014-a548-4e6c-985f-d15e678891a3"),
                    Name="Medium"
                },
                new Difficulty
                {
                    Id=Guid.Parse("c6b52700-eb3c-49ea-aadc-8694626b36a6"),
                    Name="Hard"
                }
            };
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            var regions = new List<Region>()
            {
                new Region
                {
                    Id = Guid.Parse("9d38fc25-b457-4506-a9ea-18edb08c2f66"),
                    Name = "Auckland",
                    Code = "AKL",
                    ImgUrl = "https://example.com/auckland.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("9c7b0c82-3e51-40dd-b99b-0a22c8917dba"),
                    Name = "Wellington",
                    Code = "WLG",
                    ImgUrl = "https://example.com/wellington.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("66e3db30-10c3-48cf-a609-7d03e2e44953"),
                    Name = "Nelson",
                    Code = "NSN",
                    ImgUrl = "https://example.com/nelson.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("974a0b82-e62f-4e07-b4bd-561f5f2272cd"),
                    Name = "Southland",
                    Code = "STL",
                    ImgUrl = "https://example.com/southland.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("ce0d24d1-414b-4799-a04e-d9cf09119e4a"),
                    Name = "Bay Of Plenty",
                    Code = "BOP",
                    ImgUrl = "https://example.com/bay-of-plenty.jpg"
                }
            };
            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
