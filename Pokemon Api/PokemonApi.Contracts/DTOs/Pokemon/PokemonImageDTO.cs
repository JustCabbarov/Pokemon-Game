using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace PokemonApi.Contracts.DTOs.Pokemon
{
    public class PokemonImageDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public IFormFile? Image { get; set; }
        public bool IsWild { get; set; }
        public bool IsLegendary { get; set; }

        public int CategoryId { get; set; }

        public int AbilityId { get; set; }
    }
}
