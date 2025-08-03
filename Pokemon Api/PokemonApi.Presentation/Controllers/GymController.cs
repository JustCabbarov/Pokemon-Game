using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs.Gym;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GymController : ControllerBase
    {
        private readonly IGymService _gymService;
        private readonly IUnityOfWork _unitOfWork;
        private readonly IGenericRepository<Gym> _genericBadgeRepository;

        public GymController(IGymService gymService, IUnityOfWork unitOfWork, IGenericRepository<Gym> genericBadgeRepository)
        {
            _gymService = gymService;
            _unitOfWork = unitOfWork;
            _genericBadgeRepository = genericBadgeRepository;
        }

        [HttpPost("CreateGym")]
        public async Task<IActionResult> CreateGym([FromBody] GymCreateDTO gym)
        {

            var createdGym = await _gymService.CreateGym(gym);
            return CreatedAtAction(nameof(CreateGym), new { id = createdGym.Id }, createdGym);



        }
        [HttpGet("GetAllGymsWithIncludes")]
        public async Task<IActionResult> GetAllGymsWithIncludes()
        {
            var gyms = await _gymService.GetAllGymsWithIncludes();
            return Ok(gyms);
        }
        [HttpGet("GetGymByIdWithIncludes/{id}")]
        public async Task<IActionResult> GetGymByIdWithIncludes(int id)
        {
            var gym = await _gymService.GetGymByIdWithIncludes(id);
            if (gym == null)
            {
                return NotFound($"Gym with ID {id} not found.");
            }
            return Ok(gym);
        }
    }
}