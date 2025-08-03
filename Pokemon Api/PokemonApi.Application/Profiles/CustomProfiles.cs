using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PokemonApi.Contracts.DTOs;
using PokemonApi.Contracts.DTOs.Badge;
using PokemonApi.Contracts.DTOs.Gym;
using PokemonApi.Contracts.DTOs.Pokemon;
using PokemonApi.Contracts.DTOs.Tournament;
using PokemonApi.Contracts.DTOs.TournamentBattle;
using PokemonApi.Contracts.DTOs.TournamentIthem;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Application.Profiles
{
    public class CustomProfiles :Profile
    {
        public CustomProfiles()
        {
            CreateMap<PokemonCategory, PokemonCategoryDTO>()  .ReverseMap();
            CreateMap<PokemonAbility, PokemonAbilityDTO>()  .ReverseMap();
            CreateMap<Pokemon, PokemonDTO>().ReverseMap();


            CreateMap<Pokemon, PokemonShowDTO>()
                .ForMember(dest => dest.CurrentStats,
                    opt => opt.MapFrom(src =>
                        src.TrainerPokemons != null
                        && src.TrainerPokemons.Any(tp => tp.CurrentStats != null)
                            ? src.TrainerPokemons.FirstOrDefault(tp => tp.CurrentStats != null).CurrentStats
                            : null))
                .ForMember(dest => dest.Level,
                    opt => opt.MapFrom(src =>
                        src.TrainerPokemons != null
                        && src.TrainerPokemons.Any(tp => tp.CurrentStats != null)
                            ? src.TrainerPokemons.FirstOrDefault(tp => tp.CurrentStats != null).CurrentStats.Level
                            : 0))
                .ForMember(dest => dest.Category,
                    opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.Ability,
                    opt => opt.MapFrom(src => src.Ability))
                .ForMember(dest => dest.Image,
                    opt => opt.MapFrom(src => src.Image));




            //CreateMap<Pokemon, PokemonShowDTO>().ReverseMap();
            CreateMap<TournamentItems, TournamentIThemCreateDTO>().ReverseMap();
           CreateMap<TournamentItems, TournamentIthemShowDTO>().ReverseMap();
           CreateMap<TournamentCreateDTO, Tournament>().ReverseMap();
           CreateMap<TournamentShowDTO, Tournament>().ReverseMap();
           CreateMap<TournamentBattleDTO, Tournament>().ReverseMap();
            CreateMap<PokemonStatsDTO, PokemonStats>().ReverseMap();


            CreateMap<Trainer, TrainerDTO>().ReverseMap();
            CreateMap<PokemonStatsDTO, PokemonStats>();
            CreateMap<BadgeCreateDTO, Badge>().ReverseMap();
            CreateMap<BadgeShowDTO, Badge>().ReverseMap();
            CreateMap<BadgeEffectDTO, BadgeEffect>().ReverseMap();
            CreateMap<GymCreateDTO, Gym>().ReverseMap();
            CreateMap<GymShowDTO, Gym>().ReverseMap();




        }
    }
}
