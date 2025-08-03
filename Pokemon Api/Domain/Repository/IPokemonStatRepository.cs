using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Domain.Repository
{
    public interface IPokemonStatRepository : IGenericRepository<PokemonStats>
    {
        Task<PokemonStats> GetPokemonStatsByPokemonIdAsync(int pokemonId);
    }
}
