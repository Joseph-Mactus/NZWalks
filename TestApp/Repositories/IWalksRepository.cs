using Microsoft.AspNetCore.Mvc;
using TestApp.Models.Domain;

namespace TestApp.Repositories
{
    public interface IWalksRepository
    {
        Task<Walk> CreateWalk(Walk walk);
        Task <List<Walk>> GetAllWalk(string ? filterOn=null, string ? filterQuery=null,
            string? sortBy=null, bool isAscending=true, int pagenumber=1,int pagesize=1000);
        Task<Walk?>GetById(Guid id);

        Task<Walk?> UpdateWalk(Guid id, Walk walk);
        Task<Walk?> deleteWalk(Guid id);
    }
}
