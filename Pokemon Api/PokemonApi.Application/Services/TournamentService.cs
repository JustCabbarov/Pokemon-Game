using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs.Tournament;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Enums;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class TournamentService : GenericService<TournamentCreateDTO, Tournament>, ITournamentService
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IGenericRepository<Tournament> _tournamentService;
        private readonly IGenericRepository<TournamentBattle> _battle;
        private readonly IGenericRepository<TournamentItems> _genericRepository;
        private readonly IUnityOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<Trainer> _trainerGeneric;

        public TournamentService(IGenericRepository<Tournament> tournamentService, IGenericRepository<TournamentItems> genericRepository, IUnityOfWork unitOfWork, IMapper mapper, IGenericRepository<Trainer> trainerGeneric, IGenericRepository<TournamentBattle> battle, ITournamentRepository tournamentRepository) : base(mapper, tournamentService, unitOfWork)
        {
            _tournamentService = tournamentService;
            _genericRepository = genericRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _trainerGeneric = trainerGeneric;
            _battle = battle;
            _tournamentRepository = tournamentRepository;
        }

        public async Task<TournamentShowDTO> CreateTournament(TournamentCreateDTO tournament)
        {


      
            var data = _mapper.Map<Tournament>(tournament);

            var trainers = await _trainerGeneric.GetAllAsync();
            var npcList = trainers.Where(x => x.IsNpc).ToList();

 
            int npcCountNeeded = data.Difficulty switch
            {
                DifficultyLevel.Easy => 4,
                DifficultyLevel.Hard => 8,
                DifficultyLevel.Extreme => 12
            };

            if (npcList.Count < npcCountNeeded)
                throw new Exception($"Not enough NPC trainers to create a tournament. Required: {npcCountNeeded}, Available: {npcList.Count}");

            var random = new Random();
            var selectedNpcs = npcList.OrderBy(x => random.Next()).Take(npcCountNeeded).ToList();

            data.Battles = selectedNpcs.Select((npc, index) => new TournamentBattle
            {
                BattleOrder = index + 1,
                EnemyTrainerId = npc.Id,
                IsCompleted = false,
                IsWon = false
            }).ToList();

            foreach (var battle in data.Battles)
            {
                await _battle.AddAsync(battle);
            }

            var items = await _genericRepository.GetAllAsync();
            var rewardItem = items.OrderBy(x => random.Next()).FirstOrDefault();

            if (rewardItem == null)
                throw new Exception("No reward item available.");

            data.RewardId = rewardItem.Id;
          

            data.StartDate = DateTime.UtcNow;

            await _tournamentService.AddAsync(data);
            await _unitOfWork.SaveChangesAsync();

            var result = _mapper.Map<TournamentShowDTO>(data);
            return result;
        }

        public async Task<TournamentShowDTO> GetTournamentById(int id)
        {
            var data = await _tournamentRepository.GetTournamentByIdAsync(id);
            if (data == null)
            {
                throw new Exception($"Tournament with ID {id} not found.");
            }
            var result = _mapper.Map<TournamentShowDTO>(data);
            return result;
        }
    }
}

