using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApp.Models.Domain;
using TestApp.Models.DTO;
using TestApp.Repositories;

namespace TestApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalksRepository walksRepository;

        public WalksController(IMapper mapper, IWalksRepository walksRepository)
        {
            this.mapper = mapper;
            this.walksRepository = walksRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDTO addWalkRequestDTO)
        {
            var WalkDomain = mapper.Map<Walk>(addWalkRequestDTO);
            await walksRepository.CreateWalk(WalkDomain);
            return Ok(mapper.Map<AddWalkRequestDTO>(WalkDomain));
        }
        [HttpGet]
        public async Task<IActionResult> GetAllWalks([FromQuery]string? filterOn, [FromQuery] string? filterquery,
            [FromQuery] string? sortBy, [FromQuery] bool? isAscending , [FromQuery] int pagenumber = 1, [FromQuery] int pagesize=1000)
        {
            var WalkDomain = await walksRepository.GetAllWalk( filterOn,filterquery,sortBy ,isAscending ?? true ,pagenumber,pagesize);
            return Ok(mapper.Map<List<WalkDTO>>(WalkDomain));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult>GetById([FromRoute]Guid id)
        {
            var WalkDomainModel = await walksRepository.GetById(id);
            if (WalkDomainModel == null){
                return NotFound();
            }
            return Ok(mapper.Map<WalkDTO>(WalkDomainModel));
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateWalks([FromRoute] Guid id, UpdateWalksDTO updateWalksDTO)
        {
            var WalksModel = mapper.Map<Walk>(updateWalksDTO);
            WalksModel= await walksRepository.UpdateWalk(id, WalksModel); 
            if (WalksModel == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<UpdateWalksDTO>(WalksModel));

        }
        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> deleteWalk([FromRoute] Guid id)
        {
            var deletemodel = await walksRepository.deleteWalk(id);
            if (deletemodel == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<WalkDTO>(deletemodel));
        }
    }
}
