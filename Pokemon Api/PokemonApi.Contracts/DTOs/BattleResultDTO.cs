using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Contracts.DTOs
{
    public class BattleResultDTO
    {
        public int WildPokemonId { get; set; }
       
        public List<string> BattleLog { get; set; }
        public bool IsVictory { get; set; }= false;
    }
}
