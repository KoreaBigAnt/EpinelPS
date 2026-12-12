using EpinelPS.Data;
using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character.Counsel;

[GameRequest("/character/counsel/quick")]
public class QuickCounsel : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqCharacterQuickCounsel req = await ReadData<ReqCharacterQuickCounsel>();
        User user = GetUser();

        ResCharacterQuickCounsel response = new();

        foreach (KeyValuePair<CurrencyType, long> currency in user.Currency)
        {
            response.Currencies.Add(new NetUserCurrencyData() { Type = (int)currency.Key, Value = currency.Value });
        }

        var bond = BondProgress.Counsel(user, req.NameCode);
        response.Attractive = bond;
        response.Exp = BondProgress.Increase(user, GameContext, bond, 100);
        JsonDb.Save();
        await WriteDataAsync(response);
    }
}
