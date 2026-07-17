using TestApp.Models.Domain;

namespace TestApp.Repositories
{
    public interface IWalksRepository
    {
        Task<Walk> CreateWalk(Walk walk);
        Task <List<Walk>> GetAllWalk(string ? filterOn=null, string ? filterQuery=null);
        Task<Walk?>GetById(Guid id);

        Task<Walk?> UpdateWalk(Guid id, Walk walk);
        Task<Walk?> deleteWalk(Guid id);
    }
}
