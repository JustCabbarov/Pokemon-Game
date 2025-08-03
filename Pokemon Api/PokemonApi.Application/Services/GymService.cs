using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs.Gym;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class GymService : IGymService
    {
        private readonly IGymRepository _genericRepository;
        private readonly IGenericRepository<Badge> _genericBadgeRepository;
        private readonly IUnityOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GymService(IGymRepository genericRepository, IGenericRepository<Badge> genericBadgeRepository, IUnityOfWork unitOfWork, IMapper mapper)
        {
            _genericRepository = genericRepository;
            _genericBadgeRepository = genericBadgeRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GymCreateDTO> CreateGym(GymCreateDTO gymDto)
        {
            var badges = await _genericBadgeRepository.GetAllAsync();

            if (badges == null || !badges.Any())
            {
               
                throw new InvalidOperationException("No badges found to assign.");
               
            }

            var random = new Random();
            int index = random.Next(badges.Count);

            var gym = new Gym
            {
                Name = gymDto.Name,
                Location = gymDto.Location,
                BadgeId = badges[index].Id, 
             
            };

          await _genericRepository.AddAsync(gym);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<GymCreateDTO>(gym);


        }

        public async Task<List<GymShowDTO>> GetAllGymsWithIncludes()
        {
          var gyms = await _genericRepository.GetAllGymWithIncludes();
            return _mapper.Map<List<GymShowDTO>>(gyms);
        }

        public async Task<GymShowDTO> GetGymByIdWithIncludes(int id)
        {
            var data = await _genericRepository.GetByIdGymWithIncludes(id);
            if (data == null)
            {
                throw new KeyNotFoundException($"Gym with ID {id} not found.");
            }
            return _mapper.Map<GymShowDTO>(data);

        }
    }
}
