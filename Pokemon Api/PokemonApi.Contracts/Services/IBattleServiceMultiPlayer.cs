using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Contracts.Services
{
    public interface IBattleServiceMultiPlayer
    {

        List<RoomInfo> GetAvailableRooms();
        public Task<string> CreateRoomAsync(string connectionId, int trainerId, int pokemonId);
        Task<string> JoinRoomAsync(string connectionId, string roomId, int trainerId, int pokemonId);
        Task HandleDisconnectAsync(string connectionId);
    }
    
}
