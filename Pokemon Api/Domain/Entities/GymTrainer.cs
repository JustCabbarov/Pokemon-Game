using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Domain.Entities
{
    public class GymTrainer : BaseEntity
    {
        public int GymId { get; set; }
        public Gym Gym { get; set; }

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        public bool isLeader { get; set; }
    }
}
