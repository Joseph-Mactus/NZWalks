using Microsoft.EntityFrameworkCore;
using TestApp.Data;
using TestApp.Models.Domain;

namespace TestApp.Repositories
{
    public class SQLWalksRepository : IWalksRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLWalksRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Walk> CreateWalk(Walk walk)
        {
            await dbContext.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk?> deleteWalk(Guid id)
        {
            var existingWalk = await dbContext.Walks.FirstOrDefaultAsync(x=>x.Id==id);
            if (existingWalk == null)
            {
                return null;
            }
            dbContext.Walks.Remove(existingWalk);
            await dbContext.SaveChangesAsync();
            return existingWalk;
        }

        public async Task<List<Walk>> GetAllWalk(string? filterOn = null, string? filterQuery = null,
            string? sortBy = null, bool isAscending = true, int pagenumber = 1, int pagesize = 1000)
            {
            //return await dbContext.Walks.Include("Region").Include("Difficulty"). ToListAsync();
            var walk = dbContext.Walks.Include("Region").Include("Difficulty").AsQueryable();  
            if(string.IsNullOrWhiteSpace(filterOn)==false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walk = walk.Where(x => x.Name.Contains(filterQuery));
                } 
            }

            //filtering 
            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walk = isAscending ? walk.OrderBy(x => x.Name) : walk.OrderByDescending(x => x.Name);
                }
                if (sortBy.Equals("Length", StringComparison.OrdinalIgnoreCase))
                {
                    walk = isAscending ? walk.OrderBy(X => X.LengthInKm): walk.OrderByDescending(x => x.LengthInKm);
                }
            }
            //Pagination
            var skipPages = (pagenumber - 1) * pagesize;


            return await walk.Skip(skipPages).Take(pagesize).ToListAsync();
        }

        public async Task<Walk> GetById(Guid id)
        {
            return await dbContext.Walks.Include("Region").Include("Difficulty").FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<Walk?> UpdateWalk(Guid id, Walk walk)
        {
            var ExsistingWalk = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if (ExsistingWalk == null)
            {
                return null;
            }
            ExsistingWalk.Name = walk.Name;
            ExsistingWalk.ImgUrl = walk.ImgUrl;
            ExsistingWalk.LengthInKm = walk.LengthInKm;
            ExsistingWalk.RegionId = walk.RegionId;
            ExsistingWalk.DifficultyId = walk.DifficultyId;
            await dbContext.SaveChangesAsync();
            return ExsistingWalk;
        }
    }
}
