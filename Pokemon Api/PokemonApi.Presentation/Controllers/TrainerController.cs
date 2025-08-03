using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        private readonly IGenericService<TrainerDTO, Trainer> _trainerService;
        private readonly ITrainerService _trainerService1;
        public TrainerController(IGenericService<TrainerDTO, Trainer> trainerService, ITrainerService trainerService1)
        {
            _trainerService = trainerService;
            _trainerService1 = trainerService1;
        }
        [HttpPost]
        public async Task<IActionResult> CreateTrainer([FromBody] TrainerDTO trainer)
        {

           var responce= await _trainerService1.CreateTrainer(trainer);
            return Ok( responce);
        }


        [HttpGet]
        public async Task<IActionResult> GetAllTrainers()
        {
            var trainers = await _trainerService.GetAllAsync();
        
            return Ok(trainers);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrainer(int id)
        {
            var result = await _trainerService.DeleteAsync(id);
           
            await _trainerService.DeleteAsync(id);
            return Ok(new { Message = "Trainer deleted successfully" });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTrainerById(int id)
        {
            var trainer = await _trainerService.GetByIdAsync(id);
           return Ok(trainer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrainer( [FromBody] TrainerDTO trainer)
        {
          
            var existingTrainer = await _trainerService.GetByIdAsync(trainer.Id);
            await _trainerService.UpdateAsync(trainer);
            return Ok(new { Message = "Trainer updated successfully", Trainer = existingTrainer });
        }
    }
}
