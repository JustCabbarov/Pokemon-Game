using Microsoft.AspNetCore.SignalR;
using PokemonApi.Contracts.Services;

namespace PokemonApi.Presentation.Hubs
{
    public class SignalRNotifier : IRealTimeNotifier
    {
        private readonly IHubContext<BattleHub> _hubContext;

        public SignalRNotifier(IHubContext<BattleHub> hubContext)
        {
            _hubContext = hubContext;
        }



        public async Task NotifyToGroupAsync(string groupName, string method, object message)
        {
            await _hubContext.Clients.Group(groupName).SendAsync(method, message);
        }
    }
}
