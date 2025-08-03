using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Contracts.DTOs.Pokemon
{
    public class PokemonDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        
        public string Image { get; set; }
        public bool IsWild { get; set; }
        public bool IsLegendary { get; set; } 

        public int CategoryId { get; set; }
     
        public int AbilityId { get; set; }
       
    
   
    }
}
