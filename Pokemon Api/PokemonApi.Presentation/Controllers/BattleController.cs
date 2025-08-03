using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.Services;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BattleController : ControllerBase
    {
        private readonly IBattleService _battleService;

        public BattleController(IBattleService battleService)
        {
            _battleService = battleService;
        }

        [HttpPost("CatchWildPokemon")]
        public async Task<IActionResult> CatchWildPokemon([FromBody] BattleDTO battleDTO)
        {
            if (battleDTO == null || battleDTO.TrainerId <= 0 || battleDTO.PokemonId <= 0)
            {
                return BadRequest("Invalid battle data.");
            }
            try
            {
                var result = await _battleService.StartBattleAsync(battleDTO);
                return Ok(new { Message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error: {ex.Message}");
            }
        }
    }
}
