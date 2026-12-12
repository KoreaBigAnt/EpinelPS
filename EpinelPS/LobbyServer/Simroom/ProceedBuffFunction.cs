using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Simroom;

[GameRequest("/simroom/proceedbufffunction")]
public class ProceedBuffFunction : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        // { "location": { "chapter": 3, "stage": 6, "order": 1 }, "event": 22116, "selectionNumber": 2, "selectionGroupElementId": 221162, "buffToDelete": 2030608 }
        ReqProceedSimRoomBuffFunction req = await ReadData<ReqProceedSimRoomBuffFunction>();
        // ReqProceedSimRoomBuffFunction Field NetSimRoomEventLocationInfo location, int event, int selectionNumber, int selectionGroupElementId, int buffToDelete
        User user = GetUser();

        // ReqProceedSimRoomBuffFunction Field SimRoomResult Result, RepeatedField<int> AcquiredBuff, RepeatedField<int> DeletedBuff
        ResProceedSimRoomBuffFunction response = new()
        {
            Result = SimRoomResult.Success
        };
        // Update 
        var location = req.Location;
        // Check
        var events = user.ResetableData.SimRoomData.Events;
        var simRoomEventIndex = location is null ? -1 : events.FindIndex(x => x.Location.Chapter == location.Chapter && x.Location.Stage == location.Stage && x.Location.Order == location.Order);
        if (simRoomEventIndex < 0)
        {
            Logging.Warn("Simulation room event not found");
            response.Result = SimRoomResult.Reset;
            await WriteDataAsync(response);
            return;
        }
        if (req.BuffToDelete > 0 && user.ResetableData.SimRoomData.Buffs.Remove(req.BuffToDelete))
            response.DeletedBuff.Add(req.BuffToDelete);

        SimRoomHelper.UpdateUserSimRoomEvent(user, index: simRoomEventIndex, events: events, selectionNumber: req.SelectionNumber, isDone: true);

        JsonDb.Save();
        await WriteDataAsync(response);
    }
}