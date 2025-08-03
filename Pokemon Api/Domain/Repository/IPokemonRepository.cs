using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Domain.Repository
{
    public interface IPokemonRepository : IGenericRepository<Pokemon>
    {
        Task<Pokemon> GetPokemonInclides(int id);
        Task<List<Pokemon>> GetPokemonWithTraineridAsync(int TrainerId);
        Task<List<Pokemon>> GetAllWildPokemonInclides();
       

    }
}
