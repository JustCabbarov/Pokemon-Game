using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.DTOs.Pokemon;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PokemonController : ControllerBase
    {
        private readonly IPokemonService _pokemonService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PokemonController(IPokemonService pokemonService, IWebHostEnvironment webHostEnvironment)
        {
            _pokemonService = pokemonService;
            _webHostEnvironment = webHostEnvironment;
        }


        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> CreatePokemon([FromForm] PokemonImageDTO pokemon)
        {
            string? imagePath = null;

            if (pokemon.Image != null)
            {
                if (!pokemon.Image.ContentType.StartsWith("image/"))
                    return BadRequest("Please upload a valid image file.");

                if (pokemon.Image.Length > 2 * 1024 * 1024)
                    return BadRequest("Image size must be less than 2MB.");

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(pokemon.Image.FileName);
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

                Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await pokemon.Image.CopyToAsync(stream);
                }

                imagePath = "/uploads/" + fileName;
            }

            var dto = new PokemonDTO
            {
                Name = pokemon.Name,
                Description = pokemon.Description,
                CategoryId = pokemon.CategoryId,
                AbilityId = pokemon.AbilityId,
                IsLegendary = pokemon.IsLegendary,
                IsWild = pokemon.IsWild,
                Image = imagePath
            };

            var data = await _pokemonService.CreatePokemon(dto);

            
            return Ok(data);
        }


        [HttpGet]
        public async Task<IActionResult> GetAllPokemonsTrainerId(int trainerId)
        {
            var pokemons = await _pokemonService.GetPokemonByTrainerId(trainerId);
            var result = new List<PokemonShowDTO>();
            foreach (var pokemon in pokemons)
            {
                var pokemo = await _pokemonService.CalculatePokemonStats(trainerId, pokemon.Id);
                if (pokemo != null)
                {
                    result.Add(pokemo);
                }
            }



            return Ok(result);
        }
        [HttpGet("AllPokemons")]
        public async Task<IActionResult> GetAllPokemons()
        {
            var pokemons = await _pokemonService.GetAllAsync();
            if (pokemons == null || !pokemons.Any())
            {
                return NotFound("No Pokemons found.");
            }
            return Ok(pokemons);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePokemon(int id)
        {
            var result = await _pokemonService.GetByIdAsync(id);

            await _pokemonService.DeleteAsync(id);
            return Ok(new { Message = "Pokemon deleted successfully" });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPokemonById(int id)
        {
            var pokemon = await _pokemonService.GetByIdAsync(id);
            if (pokemon == null)
            {
                return NotFound($"Pokemon with ID {id} not found.");
            }
            return Ok(pokemon);

        }
        [HttpPut]
        public async Task<IActionResult> UpdatePokemon(int id, [FromBody] PokemonDTO pokemon)
        {
            if (pokemon == null || string.IsNullOrEmpty(pokemon.Name))
            {
                return BadRequest("Invalid Pokemon data.");
            }
            var existingPokemon = await _pokemonService.GetByIdAsync(pokemon.Id);
            if (existingPokemon == null)
            {
                return NotFound($"Pokemon with ID not found.");
            }
            var updatedPokemon = await _pokemonService.UpdateAsync(pokemon);
            return Ok(new { Message = "Pokemon updated successfully", Pokemon = pokemon });
        }

        [HttpPost]
        [Route("AssignPokemonToTrainer")]
        public async Task<IActionResult> AssignPokemonToTrainer([FromBody] AssignPokemonDTO pokemonDTO)
        {
            if (pokemonDTO.TrainerId <= 0 || pokemonDTO.PokemonId <= 0)
            {
                return BadRequest("Invalid trainer or Pokemon ID.");
            }
            var result = await _pokemonService.AssignPokemonToTrainer(pokemonDTO);
            if (!result)
            {
                return NotFound("Trainer or Pokemon not found.");
            }
            return Ok(new { Message = "Pokemon assigned to trainer successfully." });
        }

        [HttpPost("AssignStats")]
        public async Task<IActionResult> AssignStats([FromBody] PokemonStatsDTO assignStatsDTO)
        {
            if (assignStatsDTO == null || assignStatsDTO.PokemonId <= 0)
            {
                return BadRequest("Invalid Pokemon stats data.");
            }
            var result = await _pokemonService.AssignStatToPokemon(assignStatsDTO);
            if (result == null)
            {
                return NotFound("Pokemon not found.");
            }

            return Ok(new { Message = "Stats assigned successfully.", Stats = result });

        }

        [HttpGet("WildPokemons")]
        public async Task<IActionResult> GetAllWildPokemons()
        {
            var pokemons = await _pokemonService.GetAllWildPokemonInclides();
            if (pokemons == null || !pokemons.Any())
            {
                return NotFound("No wild Pokemons found.");
            }
            return Ok(pokemons);
        }

        [HttpGet("GetPokemonInclides/{id}")]
        public async Task<IActionResult> GetPokemonInclides(int id)
        {
            var pokemon = await _pokemonService.GetPokemonInclides(id);

            if (pokemon == null)
            {
                return NotFound($"Pokemon with ID {id} not found.");
            }
            return Ok(pokemon);
        }
}}
