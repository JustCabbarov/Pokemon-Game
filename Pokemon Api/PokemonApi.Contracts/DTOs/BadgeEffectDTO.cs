using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Enums;

namespace PokemonApi.Contracts.DTOs
{
    public class BadgeEffectDTO
    {
    
        public BadgeEffectType Type { get; set; }
        public int Value { get; set; }
       
    }
}
