using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Domain.Entities
{

    public class BattleRoom
    {
        public string RoomId { get; set; }
        public List<PlayerConnection> Players { get; set; } = new List<PlayerConnection>();

        public BattleRoom(string roomId)
        {
            RoomId = roomId;
        }
    }
}
