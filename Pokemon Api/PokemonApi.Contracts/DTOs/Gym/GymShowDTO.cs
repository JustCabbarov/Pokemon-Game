

using PokemonApi.Contracts.DTOs.Badge;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Contracts.DTOs.Gym
{
    public class GymShowDTO
    {
        public string Name { get; set; }
        public string Location { get; set; }

     public BadgeShowDTO Badge { get; set; }

        public ICollection<GymTrainer>? GymTrainers { get; set; }

    }
}
