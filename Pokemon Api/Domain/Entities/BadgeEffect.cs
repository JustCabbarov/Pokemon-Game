using PokemonApi.Domain.Enums;

namespace PokemonApi.Domain.Entities
{
    public class BadgeEffect : BaseEntity
    {
        public BadgeEffectType Type { get; set; }
        public int Value { get; set; }
        public ICollection<Badge>? Badges { get; set; }


    }


}