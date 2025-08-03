using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class TrainerService : GenericService<TrainerDTO,Trainer>, ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<GymTrainer> _gymTrainerRepository;
        private readonly IGenericRepository<Gym> _gymRepository;

        private readonly IUnityOfWork _unityOfWork1;
        private readonly IMapper _mapper;


        public TrainerService(IGenericRepository<Trainer> trainerRepository, IUnityOfWork unityOfWork1, IMapper mapper, IGenericRepository<Gym> gymRepository, IGenericRepository<GymTrainer> gymTrainerRepository) : base(mapper, trainerRepository, unityOfWork1)
        {
            _trainerRepository = trainerRepository;
            _unityOfWork1 = unityOfWork1;
            _mapper = mapper;
            _gymRepository = gymRepository;
            _gymTrainerRepository = gymTrainerRepository;
        }

        public async Task<TrainerDTO> CreateTrainer(TrainerDTO trainerDTO)
        {
            var trainer = _mapper.Map<Trainer>(trainerDTO);
            await _trainerRepository.AddAsync(trainer);
            await _unityOfWork1.SaveChangesAsync();

            if (trainerDTO.IsNpc == true)
            {
                var usefulGym = new List<Gym>();
                var allgym = await _gymRepository.GetAllAsync();
                usefulGym = allgym
                .Where(x => x.GymTrainers != null && x.GymTrainers.Count < 4)
                .ToList();


                if (!usefulGym.Any())
                    return null;

                
                var randomIndex = Random.Shared.Next(0, usefulGym.Count); 
                var selectedGym = usefulGym[randomIndex];

                var result = new GymTrainer
                {
                    TrainerId = trainer.Id,
                    GymId = selectedGym.Id
                };

                await _gymTrainerRepository.AddAsync(result);
                await _unityOfWork1.SaveChangesAsync();



            }
                return _mapper.Map<TrainerDTO>(trainer) ;
        }
    }
}
