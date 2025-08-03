using PokemonApi.Domain.Enums;

namespace PokemonApi.Domain.Entities
{
    public class Tournament : BaseEntity
    {

       
        
      
            public string Name { get; set; }

            public DifficultyLevel Difficulty { get; set; }

            public DateTime StartDate { get; set; }
         
            public int RewardId { get; set; }
            public TournamentItems? Reward { get; set; }

            public List<TournamentBattle>? Battles { get; set; }
        


    }
}
