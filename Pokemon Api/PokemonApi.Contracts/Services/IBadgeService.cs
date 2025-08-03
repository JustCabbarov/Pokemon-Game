using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.Badge;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Contracts.Services
{
    public interface IBadgeService : IGenericService<BadgeCreateDTO,Badge>
    {
        public Task<bool> AssignBadgeToTrainer(int trainerId, int badgeId);
        public Task<BadgeShowDTO> GetBadgeWithEffectsAsync(int badgeId);
        public Task<BadgeShowDTO> GetBadgeWithTrainerIDAsync(int trainerId);
        public Task<List<BadgeShowDTO>> GetAllBadgeWithEffectsAsync();
        public Task<BadgeCreateDTO> CreateBadge(BadgeCreateDTO badgeDto);
    }
}
