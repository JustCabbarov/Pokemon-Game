using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PokemonCategoryController : ControllerBase
    {
        private readonly IGenericService<PokemonCategoryDTO, PokemonCategory> _pokemonCategoryService;

        public PokemonCategoryController(IGenericService<PokemonCategoryDTO, PokemonCategory> pokemonCategoryService)
        {
            _pokemonCategoryService = pokemonCategoryService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] PokemonCategoryDTO category)
        {
            if (category == null || string.IsNullOrEmpty(category.Name))
            {
                return BadRequest("Invalid category data.");
            }
            await _pokemonCategoryService.AddAsync(category);
            return Ok(new { Message = "Category created successfully", Category = category });
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _pokemonCategoryService.GetAllAsync();
            if (categories == null || !categories.Any())
            {
                return NotFound("No categories found.");
            }
            return Ok(categories);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _pokemonCategoryService.GetByIdAsync(id);
           
            await _pokemonCategoryService.DeleteAsync(id);
            return Ok(new { Message = "Category deleted successfully" });
        }
        [HttpGet("{id}")]

        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _pokemonCategoryService.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }
            return Ok(category);

        }
    }
}
