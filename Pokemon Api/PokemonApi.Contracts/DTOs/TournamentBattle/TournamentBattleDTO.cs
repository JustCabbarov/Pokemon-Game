using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.Tournament;

namespace PokemonApi.Contracts.DTOs.TournamentBattle
{
    public class TournamentBattleDTO
    {
        public int Id { get; set; }

        
        public int TournamentId { get; set; }
        public TournamentShowDTO? Tournament { get; set; }

       
        public int EnemyTrainerId { get; set; }
        public TrainerDTO? EnemyTrainer { get; set; }

       
        public bool IsCompleted { get; set; }

       
        public bool IsWon { get; set; }

        
      
    }
}
