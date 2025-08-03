using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Domain.Entities
{
    public class TrainerPokemons : BaseEntity 
    {
        public int TrainerId { get; set; }
        public Trainer? Trainer { get; set; }
        public int PokemonId { get; set; }
        public Pokemon? Pokemon { get; set; }
        public int CurrentStatsId { get; set; }
        public PokemonStats? CurrentStats { get; set; }



    }
}
