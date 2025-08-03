using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs.Tournament;
using PokemonApi.Contracts.DTOs.TournamentBattle;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TournamentController : ControllerBase
    {
        private readonly ITournamentService _tournamentService;
        private readonly ITournamentBattleSservice _tournamentBattleService;
        private readonly IGenericService<TournamentShowDTO, Tournament> _genericService;


        public TournamentController(ITournamentService tournamentService, ITournamentBattleSservice tournamentBattleService, IGenericService<TournamentShowDTO, Tournament> genericService)
        {
            _tournamentService = tournamentService;
            _tournamentBattleService = tournamentBattleService;
            _genericService = genericService;
        }


        [HttpPost("CreateTournament")]
        public async Task<IActionResult> CreateTournament([FromBody] TournamentCreateDTO tournament)
        {
            if (tournament == null)
            {
                return BadRequest("Tournament data is required.");
            }
            try
            {
                var createdTournament = await _tournamentService.CreateTournament(tournament);
                return Ok(createdTournament);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating tournament: {ex.Message}");
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetAllTournament()
        {
            var data = await _genericService.GetAllAsync();
            return Ok(data);
        }

        [HttpPost("StartBattle")]
        public async Task<IActionResult> StartBattle([FromBody] TournamentBattleCreateDTO tournament)
        {
            if (tournament == null)
            {
                return BadRequest("Tournament data is required.");
            }
            try
            {
                var createdTournament = await _tournamentBattleService.SimulateTournamentBattleAsync(tournament);
                return Ok(createdTournament);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error starting battle: {ex.Message}");
            }
        }
    }
}