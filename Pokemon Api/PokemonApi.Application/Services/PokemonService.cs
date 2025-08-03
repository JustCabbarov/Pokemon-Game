using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.DTOs.Pokemon;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Enums;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class PokemonService : GenericService<PokemonDTO, Pokemon>, IPokemonService
    {
        private readonly IPokemonRepository _repository;
        private readonly IGenericRepository<PokemonStats> _generic;
        private readonly IGenericRepository<Trainer> _trainerGeneric;
        private readonly IGenericRepository<TrainerPokemons> _trainerPokemonsGeneric;
        private readonly IBadgeService _badge;
        private readonly IUnityOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PokemonService(IPokemonRepository repository, IGenericRepository<PokemonStats> generic, IUnityOfWork unitOfWork, IMapper mapper, IBadgeService badge, IGenericRepository<Trainer> trainerGeneric, IGenericRepository<TrainerPokemons> trainerPokemonsGeneric) : base(mapper, repository, unitOfWork)
        {
            _repository = repository;
            _generic = generic;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _badge = badge;
            _trainerGeneric = trainerGeneric;
            _trainerPokemonsGeneric = trainerPokemonsGeneric;
        }

        public async Task<bool> AssignPokemonToTrainer(AssignPokemonDTO pokemonDTO)
        {
            var pokemons = await _repository.GetAllAsync();
            var pokemon = pokemons.FirstOrDefault(x => x.Id == pokemonDTO.PokemonId);
            var trainer = await _trainerGeneric.GetByIdAsync(pokemonDTO.TrainerId);
            if (pokemon == null || trainer == null)
            {
                return false;
            }
            var trainerPokemon = new TrainerPokemons
            {
                TrainerId = pokemonDTO.TrainerId,
                PokemonId = pokemonDTO.PokemonId,
                CurrentStatsId = pokemon.DefaultStatsId.Value,
            };


            await _trainerPokemonsGeneric.AddAsync(trainerPokemon);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        public async Task<PokemonShowDTO> CalculatePokemonStats(int trainerId, int pokemonId)
        {
            var pokemons = await _repository.GetPokemonWithTraineridAsync(trainerId);
          
            var pokemon = pokemons.FirstOrDefault(x => x.Id == pokemonId);
            var stats = await _generic.GetByIdAsync(pokemonId);
            int level = stats.Level;
            int exp = pokemon.Experience;
            while (exp >= level * 100)
            {
                exp -= level * 100;
                pokemon.StatPoints+=2;
                level++;
            }
            stats.Level = level;
            pokemon.Experience = exp;
            await _repository.UpdateAsync(pokemon);
            await _generic.UpdateAsync(stats);
                await _unitOfWork.SaveChangesAsync();

            if (pokemon == null) throw new Exception("Pokemon not found.");

            var trainerPokemon = pokemon.TrainerPokemons.FirstOrDefault(tp => tp.TrainerId == trainerId);
            if (trainerPokemon == null) throw new Exception("Trainer-Pokemon relationship not found.");

            var badge = await _badge.GetBadgeWithTrainerIDAsync(trainerId);
            if (badge != null && badge.BadgeEffect != null)

            {
                var effect = badge.BadgeEffect;

            
                switch (effect.Type)
                {
                    case BadgeEffectType.Attack:
                        pokemon.Attack += (pokemon.Attack * effect.Value) / 100;
                        break;

                    case BadgeEffectType.Defense:
                        pokemon.HP += (pokemon.HP * effect.Value) / 100;
                        break;

                    case BadgeEffectType.Speed:
                        trainerPokemon.CurrentStats.Speed += (trainerPokemon.CurrentStats.Speed * effect.Value) / 100;
                        break;
                }
            }




            pokemon.HP += trainerPokemon.CurrentStats.Defense * 10 + trainerPokemon.CurrentStats.Level * 30;
            pokemon.Attack += trainerPokemon.CurrentStats.Attack * 15 + trainerPokemon.CurrentStats.Level * 10;

            var result = _mapper.Map<PokemonShowDTO>(pokemon);
            return result;
        }

        public async Task<List<PokemonShowDTO>> GetPokemonByTrainerId(int trainerId)
        {
            var pokemon = await _repository.GetPokemonWithTraineridAsync(trainerId);
            if (pokemon == null) throw new Exception("Pokemon not found.");
            return _mapper.Map<List<PokemonShowDTO>>(pokemon);
        }


        public async Task<PokemonDTO> CreatePokemon(PokemonDTO pokemon)
        {

            var pokemonEntity = _mapper.Map<Pokemon>(pokemon);

            var random = new Random();
            if(pokemonEntity.IsLegendary == false)
            {
            pokemonEntity.HP = random.Next(200, 301);
            pokemonEntity.Attack = random.Next(30, 51);
               
            }else
            {
                pokemonEntity.HP = random.Next(500, 701);
                pokemonEntity.Attack = random.Next(80, 141);
            }


            var result = await _repository.AddAsync(pokemonEntity);

            // Stats yaradılır
            var pokemonStats = new PokemonStats
            {
                PokemonId = result.Id,
                Level = 1,
                Attack = 0,
                Defense = 0,
                Speed = 0,
            };

            await _generic.AddAsync(pokemonStats);
            await _unitOfWork.SaveChangesAsync();

            result.DefaultStatsId = pokemonStats.Id;
            await _repository.UpdateAsync(result);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<PokemonDTO>(result);
        }

        public async Task<PokemonStatsDTO> AssignStatToPokemon(PokemonStatsDTO pokemonStatsDTO)
        {
            var data = _mapper.Map<PokemonStats>(pokemonStatsDTO);
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            var stat = await _generic.GetByIdAsync(data.PokemonId);
            var pokemon = await _repository.GetByIdAsync(data.PokemonId);
            if (stat == null)
            {
                throw new Exception("Pokemon not found.");
            }
            stat.Level = stat.Level;
            stat.Attack += data.Attack;
            stat.Defense += data.Defense;
            stat.Speed += data.Speed;
            pokemon.StatPoints -= (data.Attack + data.Defense + data.Speed);
            pokemon.IsLegendary= true;
            await _repository.UpdateAsync(pokemon);
            await _generic.UpdateAsync(stat);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PokemonStatsDTO>(stat);


        }

        public async Task<List<PokemonShowDTO>> GetAllWildPokemonInclides()
        {
            var data = await _repository.GetAllWildPokemonInclides();
            if (data == null)
            {
                throw new Exception("No Pokemons found.");
            }
            return _mapper.Map<List<PokemonShowDTO>>(data);

        }

        public async Task<PokemonShowDTO> GetPokemonInclides(int id)
        {
         var data = await _repository.GetPokemonInclides(id);
            if (data == null)
            {
                throw new Exception("Pokemon not found.");
            }
            return _mapper.Map<PokemonShowDTO>(data);
        }
    }
}
