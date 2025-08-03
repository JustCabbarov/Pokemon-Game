using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Contracts.DTOs
{
    public class PokemonStatsDTO
    {
        public int Id { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Speed { get; set; }
        public int PokemonId { get; set; }

    }
}
