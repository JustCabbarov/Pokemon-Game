using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Domain.Entities
{
    public class TournamentBattle : BaseEntity
    {
       

        
        public int TournamentId { get; set; }
        public Tournament? Tournament { get; set; }

       
        public int EnemyTrainerId { get; set; }
        public Trainer? EnemyTrainer { get; set; }

       
        public bool IsCompleted { get; set; }

       
        public bool IsWon { get; set; }

        
        public int BattleOrder { get; set; }
    }
}
