using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class BattleService : IBattleService
    {
        private readonly IPokemonRepository _pokemonRepo;
        private readonly IPokemonService _pokemonService;
        private readonly IUnityOfWork _unityOfWork;

        public BattleService(IPokemonRepository pokemonRepo, IUnityOfWork unityOfWork, IPokemonService pokemonService)
        {
            _pokemonRepo = pokemonRepo;
            _unityOfWork = unityOfWork;
            _pokemonService = pokemonService;
        }

        public async Task<BattleResultDTO> StartBattleAsync(BattleDTO battleDTO)
        {
            var playerPokemon = await _pokemonService.CalculatePokemonStats(battleDTO.TrainerId, battleDTO.PokemonId);
            var pokemonEntity = await _pokemonRepo.GetByIdAsync(battleDTO.PokemonId);
            var wildPokemons = await _pokemonRepo.GetAllWildPokemonInclides();
            var wilds = await _pokemonRepo.GetAllWildPokemonInclides();
            wildPokemons = wildPokemons
                .Where(p => p.TrainerPokemons == null || !p.TrainerPokemons.Any(tp => tp.TrainerId == battleDTO.TrainerId))
                .ToList();

            var random = new Random();

            if (wildPokemons == null || !wildPokemons.Any())
                throw new Exception("No wild pokemons found.");

            var weightedList = new List<Pokemon>();
            foreach (var poke in wildPokemons)
            {
                int weight = poke.IsLegendary ? 1 : 2;
                for (int i = 0; i < weight; i++)
                {
                    weightedList.Add(poke);
                }
            }

            if (weightedList.Count == 0)
                throw new Exception("No valid wild pokemons for selection.");

            int randomIndex = random.Next(0, weightedList.Count);
            var wildPokemon = weightedList[randomIndex];
        
            var AssignedWildPokemon = new AssignPokemonDTO  
            {
                TrainerId = battleDTO.TrainerId,
                PokemonId = wildPokemon.Id
            };

            if (playerPokemon == null || wildPokemon == null)
            {
                return new BattleResultDTO
                {
                    WildPokemonId = 0,
                    
                    BattleLog = new List<string> { "One of the Pokemons could not be found." }
                };
            }

            int playerHp = playerPokemon.HP;
            int wildHp = wildPokemon.HP;
            int turn = 0;
            var result=new BattleResultDTO 
            {
                WildPokemonId = wildPokemon.Id,
               

            };

            var battleLog = new List<string>
             {
                 $"Battle Start: {playerPokemon.Name} vs {wildPokemon.Name}"
             };

            while (playerHp > 0 && wildHp > 0)
            {
                if (turn % 2 == 0)
                {
                    wildHp -= playerPokemon.Attack;
                    battleLog.Add($"{playerPokemon.Name} attacks! {wildPokemon.Name} HP: {Math.Max(wildHp, 0)}");
                }
                else
                {
                    playerHp -= wildPokemon.Attack;
                    battleLog.Add($"{wildPokemon.Name} attacks! {playerPokemon.Name} HP: {Math.Max(playerHp, 0)}");
                }

                turn++;
                await Task.Delay(100);
            }

            if (playerHp > 0)
            {
                battleLog.Add("Player won the battle!");
                pokemonEntity.Experience += 70;
                await _pokemonService.AssignPokemonToTrainer(AssignedWildPokemon);
                result.IsVictory = true;
            }
            else
            {
                battleLog.Add("Player lost the battle.");
                pokemonEntity.Experience += 20;
                result.IsVictory = false;
            }
            await _pokemonRepo.UpdateAsync(pokemonEntity);
            await _unityOfWork.SaveChangesAsync();
        

            result.BattleLog = battleLog;
            return result;

        }



    }
}
