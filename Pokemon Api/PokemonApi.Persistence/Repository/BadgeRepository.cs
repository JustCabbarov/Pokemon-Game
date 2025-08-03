using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;
using PokemonApi.Persistence.Data;

namespace PokemonApi.Persistence.Repository
{
    public class BadgeRepository : GenericRepository<Badge>, IBadgeRepository
    {
        private readonly PokemonDbContext _context;
        public BadgeRepository(PokemonDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Badge>> GetAllBadgeWithEffectsAsync()
        {
            var data = await _context.Badges.Include(x => x.BadgeEffect).Include(x => x.Gyms)
                .AsNoTracking().ToListAsync();
            return data;

        }

        public async Task<Badge> GetBadgeWithEffectsAsync(int badgeId)
        {
            var data = await _context.Badges.Include(x=>x.BadgeEffect).Include(x => x.Gyms)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == badgeId && !x.IsDeleted);
            return data;
        }

        public async Task<Badge> GetBadgeWithTrainerIDAsync(int trainerId)
        {
           var data = await _context.Badges.Include(x=>x.BadgeEffect).Include(x => x.TrainerBadges)
                .ThenInclude(tb => tb.Trainer)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TrainerBadges.Any(tb => tb.TrainerId == trainerId) && !x.IsDeleted);
            return data;
        }
    }
}
