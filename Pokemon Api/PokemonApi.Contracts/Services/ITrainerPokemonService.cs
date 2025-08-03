using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Contracts.Services
{
    public interface ITrainerPokemonService
    {
        public Task<bool> AssignPokemon(int trainerId, int pokemonId);
       
    }
}
