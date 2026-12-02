using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TestApp.Data
{
    public class NZwalksAuthDbContext : IdentityDbContext
    {
        public NZwalksAuthDbContext(DbContextOptions <NZwalksAuthDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var WriterRole = "054ecde0-7a65-4d05-bdcc-260bd14f56ea";
            var ReaderRole = "fb6211d3-e397-4995-acb5-e2a5f275ef01";
            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id=ReaderRole,
                    ConcurrencyStamp=ReaderRole,
                    NormalizedName="Reader".ToUpper(),
                    Name="Reader"
                },
                new IdentityRole
                {
                    Id=WriterRole,
                    ConcurrencyStamp=WriterRole,
                    NormalizedName="Writer".ToUpper(),
                    Name="Writer"
                }
            };
            builder.Entity<IdentityRole>().HasData(roles);


        }
    }
}
