using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Simroom;

[GameRequest("/simroom/simplemode/selectbuff")]
public class SimpleModeSelectBuff : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        // { "buffToAdd": 1010106, "buffToDelete": 1010105 }
        ReqSelectSimRoomSimpleModeBuff req = await ReadData<ReqSelectSimRoomSimpleModeBuff>();
        User user = GetUser();


        List<int> buffs = user.ResetableData.SimRoomData.Buffs;
        List<int> legacyBuffs = user.ResetableData.SimRoomData.LegacyBuffs;
        if (req.BuffToDelete > 0)
        {
            if (buffs.Contains(req.BuffToDelete)) buffs.Remove(req.BuffToDelete);
            if (legacyBuffs.Contains(req.BuffToDelete)) legacyBuffs.Remove(req.BuffToDelete);
        }

        if (req.BuffToAdd > 0)
        {
            if (!buffs.Contains(req.BuffToAdd)) buffs.Add(req.BuffToAdd);
            if (!legacyBuffs.Contains(req.BuffToAdd)) legacyBuffs.Add(req.BuffToAdd);
        }

        ResSelectSimRoomSimpleModeBuff response = new()
        {
            Result = SimRoomResult.Success,
            NextSimpleModeBuffSelectionInfo = new()
            {
                RemainingBuffSelectCount = Math.Max(0, 8 - buffs.Count),
                BuffOptions = { buffs },
            },
        };

        user.ResetableData.SimRoomData.Entered = false;

        JsonDb.Save();

        await WriteDataAsync(response);
    }
}