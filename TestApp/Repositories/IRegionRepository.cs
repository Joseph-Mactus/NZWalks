using TestApp.Models.Domain;
using TestApp.Models.DTO;

namespace TestApp.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> GetAllAsync();
        Task<Region?> GetById(Guid id);
        Task<Region> CreateRegion(Region region);
        Task<Region?>UpdateRegionDTO(Guid id, Region region);
        Task<Region?> DeleteRegion(Guid id);
        
    }


}
