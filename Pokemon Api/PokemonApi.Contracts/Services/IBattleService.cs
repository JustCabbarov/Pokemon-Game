using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs;

namespace PokemonApi.Contracts.Services
{
    public interface IBattleService
    {
        public Task<BattleResultDTO> StartBattleAsync(BattleDTO battleDTO);
    }
}
