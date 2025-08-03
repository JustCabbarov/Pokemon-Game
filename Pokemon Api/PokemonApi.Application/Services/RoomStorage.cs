using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Domain.Entities;
    using System.Collections.Concurrent;

namespace PokemonApi.Application.Services
{

    public class RoomStorage
    {
        public ConcurrentDictionary<string, BattleRoom> Rooms { get; } = new ConcurrentDictionary<string, BattleRoom>();
    }

}
