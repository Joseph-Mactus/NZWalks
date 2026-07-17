using Microsoft.EntityFrameworkCore;
using TestApp.Data;
using TestApp.Models.Domain;

namespace TestApp.Repositories
{
    public class SQLRegionRepository : IRegionRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLRegionRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Region> CreateRegion(Region region)
        {
            await dbContext.Regions.AddAsync(region);
            await dbContext.SaveChangesAsync();
            return region;
        }

        public Task<List<Region>> GetAllAsync()
        {
            return dbContext.Regions.ToListAsync();
        }


        public async Task<Region ?>GetById(Guid id)
        {
            return await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Region?> UpdateRegionDTO(Guid id, Region region)
        {
            var existingRegion = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if (existingRegion == null)
            {
                return null;
            }
            else
            {
                existingRegion.Name = region.Name;
                existingRegion.Code = region.Code;
                existingRegion.ImgUrl = region.ImgUrl;
                await dbContext.SaveChangesAsync();
                return (existingRegion);
            }
        }

        public async Task<Region?> DeleteRegion(Guid id)
        {
            var ExistOrNot = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
            if( ExistOrNot == null){
                return null;
            }
            else
            {
                 dbContext.Regions.Remove(ExistOrNot);
                dbContext.SaveChanges();
                return (ExistOrNot);
            }
            return null;
        }

    }
}
