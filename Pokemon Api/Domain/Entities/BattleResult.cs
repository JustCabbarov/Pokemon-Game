using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Domain.Entities
{

    public class BattleResult : BaseEntity
    {
    
        public string RoomId { get; set; }
        public int Trainer1Id { get; set; }
        public int Trainer2Id { get; set; }
        public int WinnerTrainerId { get; set; }
        public string BattleLog { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
