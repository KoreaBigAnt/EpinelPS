using EpinelPS.Data;
using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character;

[GameRequest("/character/synchrodevice/deviceoneclick")]
public class SynchroDeviceOneClick : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqSynchroDeviceOneClick req = await ReadData<ReqSynchroDeviceOneClick>();
        User user = GetUser();
        ResSynchroDeviceOneClick response = new();
        lock (user)
        {
            int gained = user.RaiseSynchro(req.SynchroLv);
            if (gained > 0)
            {
                user.AddTrigger(Trigger.CharacterLevelUpCount, gained);
                JsonDb.Save();
            }
            response.SynchroLv = user.GetSynchroLevel();
            foreach (var currency in user.Currency)
                response.Currencies.Add(new NetUserCurrencyData { Type = (int)currency.Key, Value = currency.Value });
        }
        await WriteDataAsync(response);
    }
}
