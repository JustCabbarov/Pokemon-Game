using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonApi.Contracts.DTOs.SignalR;
using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;

namespace PokemonApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MultiPlayerController : ControllerBase
    {


        private readonly IBattleServiceMultiPlayer _battleService;

        public MultiPlayerController(IBattleServiceMultiPlayer battleService)
        {
            _battleService = battleService;
        }

       
       
        [HttpGet("rooms")]
        public ActionResult<List<RoomInfo>> GetAvailableRooms()
        {
            var rooms = _battleService.GetAvailableRooms();
            return Ok(rooms);
        }


        
        [HttpPost("create")]
        public async Task<ActionResult<string>> CreateRoom([FromBody] CreateRoomRequest req)
        {
            
            var roomId = await _battleService.CreateRoomAsync(connectionId: Guid.NewGuid().ToString(),
                                                            trainerId: req.TrainerId,
                                                            pokemonId: req.PokemonId);
            return Ok(roomId);
        }

       
        [HttpPost("join")]
        public async Task<ActionResult<string>> JoinRoom([FromBody] JoinRoomRequest req)
        {
            var roomId = await _battleService.JoinRoomAsync(connectionId: Guid.NewGuid().ToString(),
                                                            roomId: req.RoomId,
                                                            trainerId: req.TrainerId,
                                                            pokemonId: req.PokemonId);
            return Ok(roomId);
        }
    }
}
