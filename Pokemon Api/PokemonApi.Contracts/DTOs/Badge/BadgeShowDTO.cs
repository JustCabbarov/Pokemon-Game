using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.Gym;

namespace PokemonApi.Contracts.DTOs.Badge
{
    public class BadgeShowDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public BadgeEffectDTO BadgeEffect { get; set; }
        public List<GymCreateDTO> Gyms { get; set; }
    }
}
