using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Intercept;

[GameRequest("/intercept/Anomalous/Finish")]
public class FinishAnomalousIntercept : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqFinishInterceptAnomalous req = await ReadData<ReqFinishInterceptAnomalous>();
        var user = GetUser();
        ResFinishInterceptAnomalous response = new() { MaxTicketCount = JsonDb.Instance.MaxInterceptionCount };
        lock (user)
        {
            if (user.ResetableData.ActiveAnomalousBoss == req.InterceptAnomalousId)
            {
                response.Reward = InterceptionHelper.ClearAnomalous(user, req.InterceptAnomalousId, req.DamageDealt);
                if (response.Reward != null) JsonDb.Save();
            }
            response.TodayRemainingTickets = InterceptionHelper.Remaining(user);
        }
        await WriteDataAsync(response);
    }
}
