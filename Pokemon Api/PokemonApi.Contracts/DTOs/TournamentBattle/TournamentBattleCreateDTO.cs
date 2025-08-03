
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PokemonApi.Contracts.DTOs.Tournament;

namespace PokemonApi.Contracts.DTOs.TournamentBattle
{
    public class TournamentBattleCreateDTO

    {
   


        public int TournamentId { get; set; }
        

        public int UserId { get; set; }
        public int UserPokemonId { get; set; }



    }
}
