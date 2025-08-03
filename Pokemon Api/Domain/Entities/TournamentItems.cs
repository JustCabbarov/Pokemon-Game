using PokemonApi.Domain.Enums;

namespace PokemonApi.Domain.Entities
{
    public class TournamentItems : BaseEntity
    {

        public string Name { get; set; } 
        public ItemEffectType Effect { get; set; } 
        public int Value { get; set; }
        public int? TrainerId { get; set; }
        Tournament? Tournament { get; set; } 


    }
}