namespace PokemonApi.Domain.Entities
{
    public class Badge : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public int BadgeEffectId { get; set; }
        public BadgeEffect BadgeEffect { get; set; }

        public ICollection<Gym>? Gyms { get; set; }
        public ICollection<TrainerBadge>? TrainerBadges { get; set; }

    }
}
