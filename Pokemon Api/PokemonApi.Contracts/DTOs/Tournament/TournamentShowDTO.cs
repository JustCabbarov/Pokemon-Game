using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.TournamentIthem;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Enums;

namespace PokemonApi.Contracts.DTOs.Tournament
{
    public class TournamentShowDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public DifficultyLevel Difficulty { get; set; }

        public DateTime StartDate { get; set; }

       
        public TournamentIthemShowDTO? Reward { get; set; }

       
    }
}
