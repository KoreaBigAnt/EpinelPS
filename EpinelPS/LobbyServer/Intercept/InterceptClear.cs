using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Intercept;

[GameRequest("/intercept/clear")]
public class ClearInterceptData : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqClearIntercept req = await ReadData<ReqClearIntercept>();
        var user = GetUser();
        ResClearIntercept response;
        lock (user)
        {
            var reward = InterceptionHelper.Clear(user, req.Intercept, req.InterceptId, req.Damage);
            response = new()
            {
                Intercept = req.Intercept,
                InterceptId = req.InterceptId,
                TicketCount = Math.Max(0, user.ResetableData.InterceptionTickets),
                MaxTicketCount = JsonDb.Instance.MaxInterceptionCount,
                Reward = reward
            };
            if (reward != null) JsonDb.Save();
        }
        await WriteDataAsync(response);
    }
}
