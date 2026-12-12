using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Simroom;

[GameRequest("/simroom/selectbuff")]
public class SelectBuff : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        // {"location":{"chapter":3,"stage":4,"order":3},"event":111011152,"buffToAdd":1030504}
        ReqSelectSimRoomBuff req = await ReadData<ReqSelectSimRoomBuff>();
        User user = GetUser();

        ResSelectSimRoomBuff response = new()
        {
            Result = SimRoomResult.Success
        };

        lock (user)
        {
            var room = user.ResetableData.SimRoomData;
            var location = req.Location;
            var index = location == null ? -1 : room.Events.FindIndex(x =>
                x.Location.Chapter == location.Chapter && x.Location.Stage == location.Stage &&
                x.Location.Order == location.Order && x.Battle.Id == req.Event);
            if (index < 0 || room.Events[index].Battle.Progress != (int)SimRoomBattleEventProgress.RewardWaiting ||
                (req.BuffToAdd > 0 && !room.Events[index].Battle.BuffOptions.Contains(req.BuffToAdd)))
            {
                response.Result = SimRoomResult.Reset;
            }
            else
            {
                if (req.BuffToDelete > 0) room.Buffs.Remove(req.BuffToDelete);
                if (req.BuffToAdd > 0 && !room.Buffs.Contains(req.BuffToAdd)) room.Buffs.Add(req.BuffToAdd);
                SimRoomHelper.UpdateUserSimRoomEvent(user, index, room.Events,
                    battleProgress: (int)SimRoomBattleEventProgress.RewardReceived);
                if (location!.Stage == room.Events.Max(x => x.Location.Stage))
                {
                    response.Reward = SimRoomHelper.SimRoomReceivedReward(user, room.CurrentDifficulty, location.Chapter);
                    response.RewardByOverclock = SimRoomHelper.SimRoomOverclockReceivedReward(user);
                    SimRoomHelper.UpdateOverclockHighScoreData(user, location);
                    SimRoomHelper.RecordClear(user);
                }
                JsonDb.Save();
            }
        }
        await WriteDataAsync(response);
    }
}
