using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Intercept;

[GameRequest("/intercept/Anomalous/Enter")]
public class EnterAnomalousIntercept : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqEnterInterceptAnomalous req = await ReadData<ReqEnterInterceptAnomalous>();
        var user = GetUser();
        ResEnterInterceptAnomalous response = new();
        lock (user)
        {
            if (InterceptionHelper.Available(req.InterceptAnomalousId) && InterceptionHelper.Remaining(user) > 0)
            {
                user.ResetableData.ActiveAnomalousBoss = req.InterceptAnomalousId;
                user.WeeklyResetableData.LastAnomalousOrder = Data.GameData.Instance.AnomalousBosses[req.InterceptAnomalousId].Order;
                JsonDb.Save();
            }
        }
        await WriteDataAsync(response);
    }
}
