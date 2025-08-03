using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Contracts.Services
{
    public interface ITrainerService : IGenericService<TrainerDTO,Trainer>
    {
        Task<TrainerDTO> CreateTrainer(TrainerDTO trainerDTO);
    }
}
