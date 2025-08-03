using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Contracts.DTOs.SignalR
{
    public class CreateRoomRequest
    {
        public int TrainerId { get; set; }
        public int PokemonId { get; set; }
    }

}
