using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PokemonAbilityController : ControllerBase
    {
        private readonly IGenericService<PokemonAbilityDTO, PokemonAbility> _pokemonAbilityService;

        public PokemonAbilityController(IGenericService<PokemonAbilityDTO, PokemonAbility> pokemonAbilityService)
        {
            _pokemonAbilityService = pokemonAbilityService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAbility([FromBody] PokemonAbilityDTO ability)
        {
            if (ability == null || string.IsNullOrEmpty(ability.Name))
            {
                return BadRequest("Invalid ability data.");
            }
            await _pokemonAbilityService.AddAsync(ability);
            return Ok(new { Ability = ability });
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAbilities()
        {
            var abilities = await _pokemonAbilityService.GetAllAsync();
            if (abilities == null || !abilities.Any())
            {
                return NotFound("No abilities found.");
            }
            return Ok(abilities);
        }
        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteAbility(int id)
        {
            var result = await _pokemonAbilityService.GetByIdAsync(id);
           
            await _pokemonAbilityService.DeleteAsync(id);

            return Ok(new { Message = "Ability deleted successfully" });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAbilityById(int id)
        {
            var ability = await _pokemonAbilityService.GetByIdAsync(id);
            if (ability == null)
            {
                return NotFound($"Ability with ID {id} not found.");
            }
            return Ok(ability);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAbility(int Id , [FromForm] PokemonAbilityDTO ability)
        {
            if (ability == null || string.IsNullOrEmpty(ability.Name))
            {
                return BadRequest("Invalid ability data.");
            }
            var existingAbility = await _pokemonAbilityService.GetByIdAsync(Id);
            if (existingAbility == null)
            {
                return NotFound($"Ability with ID  not found.");
            }
       
            var updatedAbility = await _pokemonAbilityService.UpdateAsync(ability);
            return Ok(new { Message = "Ability updated successfully", Ability = updatedAbility });
        }
    }
}
