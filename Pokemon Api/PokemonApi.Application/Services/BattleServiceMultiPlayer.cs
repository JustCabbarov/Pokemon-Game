
using System.Collections.Concurrent;
using System.Collections.Generic;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;

using PokemonApi.Contracts.Services;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;

namespace PokemonApi.Application.Services
{
    public class BattleServiceMultiPlayer : IBattleServiceMultiPlayer
    {
        private readonly RoomStorage _roomStorage;

        private readonly IPokemonService _pokemonService;
        private readonly IGenericRepository<BattleResult> _battleResultRepository;
        private readonly IUnityOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRealTimeNotifier _notifier;

        public BattleServiceMultiPlayer(RoomStorage roomStorage,
                                        IPokemonService pokemonService,
                                        IGenericRepository<BattleResult> battleResultRepository,
                                        IUnityOfWork unitOfWork,
                                        IMapper mapper,
                                        IRealTimeNotifier notifier)
        {
            _roomStorage = roomStorage;
            _pokemonService = pokemonService;
            _battleResultRepository = battleResultRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _notifier = notifier;
        }

        public List<RoomInfo> GetAvailableRooms()
        {
            return _roomStorage.Rooms.Values
                .Where(x => x.Players.Count == 1)
                .Select(x => new RoomInfo
                {
                    RoomId = x.RoomId,
                    HostTrainerId = x.Players[0].TrainerId
                })
                .ToList();
        }

        public Task<string> CreateRoomAsync(string connectionId, int trainerId, int pokemonId)
        {
            string roomId = Guid.NewGuid().ToString();
            var room = new BattleRoom(roomId);

            _roomStorage.Rooms.TryAdd(roomId, room);
            return Task.FromResult(roomId);
        }

        public async Task<string> JoinRoomAsync(string connectionId, string roomId, int trainerId, int pokemonId)
        {
            if (!_roomStorage.Rooms.TryGetValue(roomId, out var room))
                throw new Exception("Room not found");

            if (room.Players.Count >= 2)
                throw new Exception("Room already full");

            room.Players.Add(new PlayerConnection(connectionId, trainerId, pokemonId));

            if (room.Players.Count == 2)
            {
                _ = Task.Run(async () => await StartBattleAsync(room));
            }

            return roomId;
        }

        private async Task StartBattleAsync(BattleRoom room)
        {
            var p1 = room.Players[0];
            var p2 = room.Players[1];

            var player1 = await _pokemonService.CalculatePokemonStats(p1.TrainerId, p1.PokemonId);
            var player2 = await _pokemonService.CalculatePokemonStats(p2.TrainerId, p2.PokemonId);

            int hp1 = player1.HP;
            int hp2 = player2.HP;
            int turn = 0;

            var log = new List<string> { $"Battle Started: {player1.Name} vs {player2.Name}" };

            await _notifier.NotifyToGroupAsync(room.RoomId, "ReceiveBattleLog", log[0]);

            while (hp1 > 0 && hp2 > 0)
            {
                string logEntry = "";

                if (turn % 2 == 0)
                {
                    hp2 -= player1.Attack;
                    logEntry = $"{player1.Name} attacks! {player2.Name} HP: {Math.Max(hp2, 0)}";

                    await _notifier.NotifyToGroupAsync(room.RoomId, "PokemonHpUpdated", new
                    {
                        TrainerId = p2.TrainerId,
                        CurrentHp = Math.Max(hp2, 0)
                    });
                }
                else
                {
                    hp1 -= player2.Attack;
                    logEntry = $"{player2.Name} attacks! {player1.Name} HP: {Math.Max(hp1, 0)}";

                    await _notifier.NotifyToGroupAsync(room.RoomId, "PokemonHpUpdated", new
                    {
                        TrainerId = p1.TrainerId,
                        CurrentHp = Math.Max(hp1, 0)
                    });
                }

                log.Add(logEntry);
                await _notifier.NotifyToGroupAsync(room.RoomId, "ReceiveBattleLog", logEntry);

                turn++;
                await Task.Delay(1000);
            }

            bool player1Wins = hp1 > 0;

            var battleResult = new BattleResult
            {
                RoomId = room.RoomId,
                Trainer1Id = p1.TrainerId,
                Trainer2Id = p2.TrainerId,
                WinnerTrainerId = player1Wins ? p1.TrainerId : p2.TrainerId,
                BattleLog = string.Join("\n", log),
                CreatedAt = DateTime.UtcNow
            };

            await _battleResultRepository.AddAsync(battleResult);
            await _unitOfWork.SaveChangesAsync();

            await _notifier.NotifyToGroupAsync(room.RoomId, "BattleEnded", new
            {
                WinnerTrainerId = battleResult.WinnerTrainerId,
                Log = log
            });

            _roomStorage.Rooms.TryRemove(room.RoomId, out _);
        }

        public Task HandleDisconnectAsync(string connectionId)
        {
            var room = _roomStorage.Rooms.Values.FirstOrDefault(x => x.Players.Any(p => p.ConnectionId == connectionId));
            if (room != null)
            {
                room.Players.RemoveAll(p => p.ConnectionId == connectionId);
                if (!room.Players.Any())
                    _roomStorage.Rooms.TryRemove(room.RoomId, out _);
            }
            return Task.CompletedTask;
        }
    }
}
