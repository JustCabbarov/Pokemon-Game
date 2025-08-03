namespace PokemonApi.Domain.Entities
{
    public class Pokemon : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public int HP { get; set; }
        public int Attack { get; set; }
        public bool IsWild { get; set; }
        public bool IsLegendary { get; set; } 
        public int Experience { get; set; } = 0;
        public string? Image { get; set; }

        public int CategoryId { get; set; }
        public PokemonCategory Category { get; set; }
        public int AbilityId { get; set; }
        public PokemonAbility Ability { get; set; }
     

        public int StatPoints { get; set; } = 3;
        public List<TrainerPokemons>? TrainerPokemons { get; set; }
      

        public int? DefaultStatsId { get; set; }
        public PokemonStats? DefaultStats { get; set; }





    }
}
