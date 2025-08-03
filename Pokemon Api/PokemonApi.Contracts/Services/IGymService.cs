using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.Gym;

namespace PokemonApi.Contracts.Services
{
    public interface IGymService
    {
        public Task<GymCreateDTO> CreateGym(GymCreateDTO gymDto);
        public Task<List<GymShowDTO>> GetAllGymsWithIncludes();
        public Task<GymShowDTO> GetGymByIdWithIncludes(int id);
    }
}
