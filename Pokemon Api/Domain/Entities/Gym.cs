namespace PokemonApi.Domain.Entities
{
    public class Gym : BaseEntity
    {
        public string Name { get; set; }
        public string Location { get; set; }
 
        public int BadgeId { get; set; }
        public Badge? Badge { get; set; }
        public ICollection<GymTrainer>? GymTrainers { get; set; }

    }
}
