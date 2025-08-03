using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Enums;

namespace PokemonApi.Contracts.DTOs.TournamentIthem
{
    
    public class TournamentIthemShowDTO
    {
        public string Name { get; set; }
        public ItemEffectType Effect { get; set; }
        public int Value { get; set; }
    }
}
