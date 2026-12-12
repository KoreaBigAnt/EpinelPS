using EpinelPS.Data;
using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character;

[GameRequest("/character/SynchroDevice/LevelUp")]
public class SynchroLevelUp : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqSynchroLevelUp req = await ReadData<ReqSynchroLevelUp>();
        User user = GetUser();

        ResSynchroLevelUp response = new();
        lock (user)
        {
            int gained = user.RaiseSynchro(user.SynchroDeviceLevel + 1);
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
