using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.DTOs.TournamentBattle;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class TournamentBattleService : ITournamentBattleSservice
    {
        private readonly ITournamentBattleRepository _tournamentBattleRepository;
        private readonly IGenericRepository<TournamentBattle> _repository;
        private readonly IGenericRepository<TournamentItems> _tournamentItems;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Tournament> _tournamentRepo;
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IUnityOfWork _unityOfWork;
        private readonly IPokemonService _pokemonService;
        private readonly IPokemonRepository _pokeRepo;
        private readonly IMapper _mapper;

        public TournamentBattleService(ITournamentBattleRepository tournamentBattleRepository, IGenericRepository<Trainer> trainerRepository, IGenericRepository<Tournament> tournamentRepo, ITournamentRepository tournamentRepository, IUnityOfWork unityOfWork, IPokemonService pokemonService, IPokemonRepository pokeRepo, IMapper mapper, IGenericRepository<TournamentBattle> repository, IGenericRepository<TournamentItems> tournamentItems)
        {
            _tournamentBattleRepository = tournamentBattleRepository;
            _trainerRepository = trainerRepository;
            _tournamentRepo = tournamentRepo;
            _tournamentRepository = tournamentRepository;
            _unityOfWork = unityOfWork;
            _pokemonService = pokemonService;
            _pokeRepo = pokeRepo;
            _mapper = mapper;
            _repository = repository;
            _tournamentItems = tournamentItems;
        }

        public async Task<List<TournamentBattleDTO>> GetBattleWIthTournamnetID(int tournamentId)
        {
            var data = await _tournamentBattleRepository.FindTurnamentBattle(tournamentId);
            if (data == null)
            {
                throw new Exception("No battles found for the given tournament ID.");
            }
            return _mapper.Map<List<TournamentBattleDTO>>(data);
        }




        public async Task<BattleResultDTO> SimulateTournamentBattleAsync(TournamentBattleCreateDTO createDTO)
        {
            var messages = new List<string>();

            var battles = await _tournamentBattleRepository.FindTurnamentBattle(createDTO.TournamentId);
            var tournament = await _tournamentRepository.GetTournamentByIdAsync(createDTO.TournamentId);
            if (battles == null || battles.Count == 0)
                throw new Exception("No battles found for this tournament.");

            var battle = battles
                .Where(b => !b.IsCompleted)
                .OrderBy(b => b.BattleOrder)
                .FirstOrDefault();



            var player = await _trainerRepository.GetByIdAsync(createDTO.UserId);
            var playerPokemon = await _pokemonService.CalculatePokemonStats(createDTO.UserId, createDTO.UserPokemonId);
            var pokemonEntity = await _pokeRepo.GetByIdAsync(createDTO.UserPokemonId);
            if (playerPokemon == null) throw new Exception("Player's Pokemon not found.");

            var opponentPokemon = battle.EnemyTrainer.TrainerPokemons.Take(1).FirstOrDefault()?.Pokemon;


            int playerHp = playerPokemon.HP;
            int opponentHp = opponentPokemon.HP;

            int turn = 0;

            messages.Add($"Battle #{battle.BattleOrder} start: {playerPokemon.Name} vs {opponentPokemon.Name}");

            while (playerHp > 0 && opponentHp > 0)
            {
                if (turn % 2 == 0)
                {
                    opponentHp -= playerPokemon.Attack;
                    messages.Add($"{playerPokemon.Name} attacks! {opponentPokemon.Name} HP: {Math.Max(opponentHp, 0)}");
                }
                else
                {
                    playerHp -= opponentPokemon.Attack;
                    messages.Add($"{opponentPokemon.Name} attacks! {playerPokemon.Name} HP: {Math.Max(playerHp, 0)}");
                }

                turn++;
                await Task.Delay(100);
            }

            if (playerHp > 0)
            {
                messages.Add($"Player won battle #{battle.BattleOrder}!");
                battle.IsCompleted = true;
                battle.IsWon = true;
                pokemonEntity.Experience += 50;
                await _repository.UpdateAsync(battle);
                await _pokeRepo.UpdateAsync(pokemonEntity);
                await _unityOfWork.SaveChangesAsync();
            }
            else
            {
                messages.Add($"Player lost battle #{battle.BattleOrder}.");
                battle.IsCompleted = false;
                battle.IsWon = false;
                pokemonEntity.Experience += 20;

                await _pokeRepo.UpdateAsync(pokemonEntity);
                await _unityOfWork.SaveChangesAsync();
                return new BattleResultDTO
                {
                    BattleLog = messages,
                    WildPokemonId = opponentPokemon.Id,
                    IsVictory = false
                };
            }

            var battleResult = new BattleResultDTO
            {
                BattleLog = messages,
                WildPokemonId = opponentPokemon.Id,
               
            };
            var tournamentItem = await _tournamentItems.GetByIdAsync(tournament.RewardId);
            var allCompleted = battles.All(b => b.IsCompleted);
            if (allCompleted)
            {

                if (player != null)
                {


                    tournamentItem.TrainerId = player.Id;
                    tournament.IsDeleted = true;
                    await _tournamentItems.UpdateAsync(tournamentItem);
                    await _tournamentRepo.UpdateAsync(tournament);
                     battleResult.IsVictory = true;

                }
            }
           
            await _pokeRepo.UpdateAsync(pokemonEntity);
            await _unityOfWork.SaveChangesAsync();
            return  battleResult;

        }
    }
}
