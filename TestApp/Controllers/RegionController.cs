using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestApp.Data;
using TestApp.Models.Domain;
using TestApp.Models.DTO;
using TestApp.Repositories;

namespace TestApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext1;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;

        public RegionController(NZWalksDbContext dbContext, IRegionRepository regionRepository, IMapper mapper)
        {
            this.regionRepository = regionRepository;
            this.dbContext1 = dbContext;
            this.mapper = mapper;
        }
        [HttpGet]
        [Authorize(Roles ="Reader")]
        public async Task <IActionResult> GetAllRegions()
        {
            
            var Regions =await regionRepository.GetAllAsync();
            //var regionDTO = new List<RegionDTO>();
            //foreach (var region in Regions)
            //{
            //    regionDTO.Add(new RegionDTO() {
            //        Id = region.Id,
            //        Code = region.Code,
            //        Name = region.Name,
            //        ImgUrl = region.ImgUrl
            //    })
            //    ;
            //}
            var regionDTO=mapper.Map<List<RegionDTO>>(Regions);
            return Ok(regionDTO);

        }
        [HttpGet]
        [Authorize(Roles = "Reader")]
        [Route("{id:guid}")]
        public async Task <IActionResult> GetRegionsById([FromRoute] Guid id)
        {
            //var regions = dbContext1.Regions.Find(id);
            var regions =await regionRepository.GetById(id);

            if (regions == null)
            {
                return NotFound();
            }
            else
            {
                //var regionDTO = new RegionDTO
                //{
                //    Id = regions.Id,
                //    Code = regions.Code,
                //    Name = regions.Name,
                //    ImgUrl = regions.ImgUrl

                //};
                var regionDTO = mapper.Map<List<RegionDTO>>(regions);

                return Ok(regionDTO);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Writer")]
        public async Task <IActionResult> CreateRegion([FromBody] AddRegionDTO addRegionDTO)
        {
            if (ModelState.IsValid)
            {
                var DomainModel = mapper.Map<Region>(addRegionDTO);


                DomainModel = await regionRepository.CreateRegion(DomainModel);
                var regionDTO = mapper.Map<RegionDTO>(DomainModel);


                return CreatedAtAction(nameof(GetRegionsById), new { id = regionDTO.Id }, regionDTO);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task <IActionResult> UpdateRegion([FromRoute] Guid id, [FromBody] UpdateRegionDTO updateRegionDTO)
        {
            //var regionModel = new Region
            //{
            //    Code = updateRegionDTO.Code,
            //    Name=updateRegionDTO.Name,
            //    ImgUrl=updateRegionDTO.ImgUrl
            //};
            var regionModel = mapper.Map<Region>(updateRegionDTO);

            regionModel = await regionRepository.UpdateRegionDTO(id,regionModel);
            if (regionModel == null)
            {
                return NotFound();
            }
            //var regionDTO = new RegionDTO
            //{
            //    Id = regionModel.Id,
            //    Name = regionModel.Name,
            //    Code = regionModel.Code,
            //    ImgUrl = regionModel.ImgUrl
            //};
            var regionDTO = mapper.Map<Region>(regionModel );
                return Ok(regionDTO);
            

        }

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task <IActionResult> deleteRegion([FromRoute] Guid id)
        {
            var regionDomain =await regionRepository.DeleteRegion(id);
            if (regionDomain == null)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
        }
        
        }
}
