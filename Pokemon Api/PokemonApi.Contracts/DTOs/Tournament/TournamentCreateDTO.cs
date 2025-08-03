using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Enums;

namespace PokemonApi.Contracts.DTOs.Tournament
{
    public class TournamentCreateDTO
    {
        public string Name { get; set; }
       public DifficultyLevel Difficulty { get; set; }
       
    }
}
