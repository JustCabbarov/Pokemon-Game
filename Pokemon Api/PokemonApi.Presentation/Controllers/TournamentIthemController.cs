using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs.TournamentIthem;
using PokemonApi.Contracts.Services;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentIthemController : ControllerBase
    {
        private readonly ITournamentIthemService _tournamentItemService;

        public TournamentIthemController(ITournamentIthemService tournamentItemService)
        {
            _tournamentItemService = tournamentItemService;
        }


        [HttpPost("CreateTournamentItem")]
        public async Task<IActionResult> CreateTournamentItem([FromBody] TournamentIThemCreateDTO tournamentItem)
        {
            if (tournamentItem == null)
            {
                return BadRequest("Tournament item data is required.");
            }
            try
            {
                var createdTournamentItem = await _tournamentItemService.CreateTournamentIthem(tournamentItem);
                return Ok(createdTournamentItem);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating tournament item: {ex.Message}");
            }
        }
    }
}
