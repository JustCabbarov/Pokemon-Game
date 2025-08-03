using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Contracts.Services
{
    public interface IRealTimeNotifier
    {
        Task NotifyToGroupAsync(string groupName, string method, object message);
    }
}
