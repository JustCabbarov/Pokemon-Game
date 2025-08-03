using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs.Badge;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BadgeController : ControllerBase
    {
        private readonly IBadgeService _badgeService;

        public BadgeController(IBadgeService badgeService)
        {
            _badgeService = badgeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBadge([FromBody] BadgeCreateDTO badgeDTO)

        {
          var data = await _badgeService.CreateBadge(badgeDTO);
            if (data == null)
            {
                return BadRequest("Badge creation failed.");
            }
            return CreatedAtAction(nameof(CreateBadge), new { id = data.Id }, data);

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _badgeService.GetAllBadgeWithEffectsAsync();
            return Ok(result);
        }

        [HttpGet("{badgeId}")]
        public async Task<IActionResult> GetBadgeWithEffectsAsync(int badgeId)
        {
            var data = await _badgeService.GetBadgeWithEffectsAsync(badgeId);
            if (data == null)
            {
                return NotFound($"Badge with ID {badgeId} not found.");
            }
            return Ok(data);
        }
    }
}
