using EpinelPS.Data;
using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character.Counsel;

[GameRequest("/character/attractive/counsel")]
public class DoCounsel : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqCharacterCounsel req = await ReadData<ReqCharacterCounsel>();
        User user = GetUser();

        ResCharacterCounsel response = new();

        foreach (KeyValuePair<CurrencyType, long> currency in user.Currency)
        {
            response.Currencies.Add(new NetUserCurrencyData() { Type = (int)currency.Key, Value = currency.Value });
        }

        var bond = BondProgress.Counsel(user, req.NameCode);
        if (req.CounselTid > 0 && !bond.CounselDialogCompleteIds.Contains(req.CounselTid))
            bond.CounselDialogCompleteIds.Add(req.CounselTid);
        response.Attractive = bond;
        response.Exp = BondProgress.Increase(user, GameContext, bond, 100);
        JsonDb.Save();
        await WriteDataAsync(response);
    }
}
