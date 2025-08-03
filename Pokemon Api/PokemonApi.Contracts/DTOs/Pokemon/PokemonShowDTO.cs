using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Contracts.DTOs.Pokemon
{
    public class PokemonShowDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Level { get; set; }
        public int StatPoints { get; set; }
        public string Image { get; set; }




        public PokemonCategoryDTO Category { get; set; }

       public PokemonStatsDTO CurrentStats { get; set; }
        public PokemonAbilityDTO Ability { get; set; }
    }
}
