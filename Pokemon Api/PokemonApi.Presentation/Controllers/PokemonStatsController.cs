using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PokemonStatsController : ControllerBase
    {
       private readonly IGenericService<PokemonStatsDTO, PokemonStats> _pokemonStatsService;
    
        public PokemonStatsController(IGenericService<PokemonStatsDTO, PokemonStats> pokemonStatsService, IGenericService<PokemonStatsDTO, PokemonStats> pokemonStats)
        {
            _pokemonStatsService = pokemonStatsService;
            
        }
        [HttpPost]
        public async Task<IActionResult> CreatePokemonStats([FromBody] PokemonStatsDTO stats)
        {
            if (stats == null )
            {
                return BadRequest("Invalid stats data.");
            }
            await _pokemonStatsService.AddAsync(stats);
            return Ok(new { Message = "Pokemon stats created successfully", Stats = stats });
        }
    
        [HttpPut]
        public async Task<IActionResult> Update( [FromBody] PokemonStatsDTO stats)
        {
            if (stats == null )
            {
                return BadRequest("Invalid stats data.");
            }
            var existingStats = await _pokemonStatsService.GetByIdAsync(stats.PokemonId);
            if (existingStats == null)
            {
                return NotFound($"Pokemon stats with ID  not found.");
            }
            await _pokemonStatsService.UpdateAsync( stats);
            return Ok(new { Message = "Pokemon stats updated successfully", Stats = stats });
        }

        [HttpGet]
       
        public async Task<IActionResult> GetStats(int id)
        {
            if (id == null)
                return BadRequest("ID cannot be null.");

            var data = await _pokemonStatsService.GetByIdAsync(id);
            if (data == null)
                return NotFound("Pokémon stats not found.");

            return Ok(data);
        }



    }
}
