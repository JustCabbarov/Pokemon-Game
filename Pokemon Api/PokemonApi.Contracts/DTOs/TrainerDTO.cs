using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonApi.Contracts.DTOs
{
    public class TrainerDTO
    {
        public int Id { get; set; }
        public string Name{ get; set; }
        public string Surname { get; set; }

        public bool IsNpc { get; set; } = false;

    }
}
