using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PokemonApi.Domain.Entities;


namespace PokemonApi.Persistence.Data
{
    public class PokemonDbContext : DbContext
    {
        public PokemonDbContext(DbContextOptions<PokemonDbContext> options)
         : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
                    modelBuilder.Entity<TrainerPokemons>()
             .HasOne(tp => tp.Trainer)
             .WithMany(t => t.TrainerPokemons)
             .HasForeignKey(tp => tp.TrainerId)
             .OnDelete(DeleteBehavior.Restrict);
         
                    modelBuilder.Entity<TrainerPokemons>()
                        .HasOne(tp => tp.Pokemon)
                        .WithMany(p => p.TrainerPokemons)
                        .HasForeignKey(tp => tp.PokemonId)
                        .OnDelete(DeleteBehavior.Restrict);
         
         
         
         
                    modelBuilder.Entity<TrainerBadge>()
            .HasOne(tb => tb.Trainer)
            .WithMany(t => t.TrainerBadges)
            .HasForeignKey(tb => tb.TrainerId)
            .OnDelete(DeleteBehavior.Restrict); // Və ya Restrict






        }

        public DbSet<Pokemon> Pokemons { get; set; }
        public DbSet<PokemonAbility> PokemonAbilities { get; set; }
        public DbSet<TournamentBattle> TournamentBattles { get; set; }
        public DbSet<PokemonStats> PokemonStats { get; set; }
        public DbSet<PokemonCategory> PokemonCategories { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainerPokemons> TrainerPokemons { get; set; }
        public DbSet<TrainerBadge> TrainerBadges { get; set; }
        public DbSet<Gym> Gyms { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<BadgeEffect> BadgeEffects { get; set; }
        public DbSet<Tournament> Tournaments { get; set; }
        public DbSet<TournamentItems> TournamentItems { get; set; }
        public DbSet<BattleResult> BattleResults { get; set; }

    }
}
