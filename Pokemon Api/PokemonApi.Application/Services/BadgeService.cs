using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs.Badge;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Enums;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class BadgeService : GenericService<BadgeCreateDTO,Badge> , IBadgeService
    {
        private readonly IBadgeRepository _genericBadgeRepository;
        private readonly IGenericRepository<BadgeEffect> _genericBadgeEffectRepository;
        private readonly IGenericRepository<TrainerBadge> _genericTrainerBadgeRepository;
        private readonly IMapper _mapper;
        private readonly IUnityOfWork _unitOfWork;

        public BadgeService(IBadgeRepository genericBadgeRepository, IGenericRepository<BadgeEffect> genericBadgeEffectRepository, IGenericRepository<TrainerBadge> genericTrainerBadgeRepository, IMapper mapper, IUnityOfWork unitOfWork) : base(mapper, genericBadgeRepository, unitOfWork)
        {
            _genericBadgeRepository = genericBadgeRepository;
            _genericBadgeEffectRepository = genericBadgeEffectRepository;
            _genericTrainerBadgeRepository = genericTrainerBadgeRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> AssignBadgeToTrainer(int trainerId, int badgeId)
        {
           var trainerBadge = new TrainerBadge
            {
                TrainerId = trainerId,
                BadgeId = badgeId
            };
            
            await _genericTrainerBadgeRepository.AddAsync(trainerBadge);
            await _unitOfWork.SaveChangesAsync();
            return true;

        }

        public async Task<BadgeCreateDTO> CreateBadge(BadgeCreateDTO badgeDto)
        {
            var values = Enum.GetValues(typeof(BadgeEffectType));
            var randomEffect = (BadgeEffectType)values.GetValue(Random.Shared.Next(values.Length));
            var value = Random.Shared.Next(10, 21);

            var badgeEffect = new BadgeEffect
            {
                Type = randomEffect,
                Value = value,
                
            };

            await _genericBadgeEffectRepository.AddAsync(badgeEffect);
            await _unitOfWork.SaveChangesAsync();

            var badge = new Badge
            {
                Name = badgeDto.Name,
                Description = badgeDto.Description,
                BadgeEffectId = badgeEffect.Id,
                
                
            };

           
            
            await _genericBadgeRepository.AddAsync(badge);

            await _unitOfWork.SaveChangesAsync();
            

            return badgeDto;
        }

        public async Task<List<BadgeShowDTO>> GetAllBadgeWithEffectsAsync()
        {
            var data = await _genericBadgeRepository.GetAllBadgeWithEffectsAsync();
            var result = _mapper.Map<List<BadgeShowDTO>>(data);
            return result;
        }

        public async Task<BadgeShowDTO> GetBadgeWithEffectsAsync(int badgeId)
        {
            var data =await _genericBadgeRepository.GetBadgeWithEffectsAsync(badgeId);
            if (data == null)
            {
                return null ;
            }
            var result = _mapper.Map<BadgeShowDTO>(data);
            return result ;

        }

        public async Task<BadgeShowDTO> GetBadgeWithTrainerIDAsync(int trainerId)
        {
           var data = await _genericBadgeRepository.GetBadgeWithTrainerIDAsync(trainerId);
            if (data == null)
            {
                return null;
            }
            var result = _mapper.Map<BadgeShowDTO>(data);
            return result;
        }
    }
}
