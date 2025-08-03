using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Domain.Repository
{
    public interface IBadgeRepository : IGenericRepository<Badge>
    {
        Task<Badge> GetBadgeWithEffectsAsync(int badgeId);
        Task<Badge> GetBadgeWithTrainerIDAsync(int trainerId);
        Task<List<Badge>> GetAllBadgeWithEffectsAsync();
    }
}
