using Microsoft.AspNetCore.SignalR;
using PokemonApi.Application.Services;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Hubs
{


    public class BattleHub : Hub
    {
        private readonly IBattleServiceMultiPlayer _battleService;

        public BattleHub(IBattleServiceMultiPlayer battleService)
        {
            _battleService = battleService;
        }

        public Task<List<RoomInfo>> GetAvailableRooms()
        {
            return Task.FromResult(_battleService.GetAvailableRooms());
        }

        public async Task<string> CreateRoom(int trainerId, int pokemonId)
        {
            var roomId = await _battleService.CreateRoomAsync(Context.ConnectionId, trainerId, pokemonId);
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            await Clients.All.SendAsync("RoomListUpdated");
            return roomId;
        }

        public async Task<string> JoinRoom(string roomId, int trainerId, int pokemonId)
        {
            var result = await _battleService.JoinRoomAsync(Context.ConnectionId, roomId, trainerId, pokemonId);

            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
           
            await Clients.All.SendAsync("RoomListUpdated");
            return result;
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await _battleService.HandleDisconnectAsync(Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }

}
