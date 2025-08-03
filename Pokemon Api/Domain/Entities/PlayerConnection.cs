using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Domain.Entities
{

    public class PlayerConnection
    {



        public string ConnectionId { get; set; }
        public int TrainerId { get; set; }
        public int PokemonId { get; set; }

        public PlayerConnection(string connectionId, int trainerId, int pokemonId)
        {
            ConnectionId = connectionId;
            TrainerId = trainerId;
            PokemonId = pokemonId;
        }
    }
}

