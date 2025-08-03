namespace PokemonApi.Domain.Entities
{
    public class Trainer : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Fame { get; set; }= 0;
        public bool IsNpc { get; set; } = false;

        public ICollection<TrainerBadge>? TrainerBadges { get; set; }
        public ICollection<TournamentItems>? TournamentItems { get; set; } = new List<TournamentItems>();

        public ICollection<TrainerPokemons>? TrainerPokemons { get; set; }
        public ICollection<GymTrainer>? GymTrainers { get; set; } 



    }


}