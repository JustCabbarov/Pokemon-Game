using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs.TournamentIthem;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Enums;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class TournamnetIthemService : ITournamentIthemService
    {
        private readonly IGenericRepository<TournamentItems> _genericRepository;
        private readonly IMapper _mapper;
        private readonly IUnityOfWork _unitOfWork;

        public TournamnetIthemService(IGenericRepository<TournamentItems> genericRepository, IMapper mapper, IUnityOfWork unitOfWork)
        {
            _genericRepository = genericRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<TournamentIthemShowDTO> CreateTournamentIthem(TournamentIThemCreateDTO tournamentIthem)
        {
            var values = Enum.GetValues(typeof(ItemEffectType));
            var randomEffect = (ItemEffectType)values.GetValue(Random.Shared.Next(values.Length));
            var value = Random.Shared.Next(10, 21);

            var item = new TournamentItems
            {
                Name = tournamentIthem.Name,
                Effect = randomEffect,
                Value = value

            };

            await _genericRepository.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<TournamentIthemShowDTO>(item);


        }
    }
}
