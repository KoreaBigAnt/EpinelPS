using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Intercept;

[GameRequest("/intercept/fastclear")]
public class FastClearInterceptData : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqFastClearIntercept req = await ReadData<ReqFastClearIntercept>();
        var user = GetUser();
        ResFastClearIntercept response = new() { MaxTicketCount = JsonDb.Instance.MaxInterceptionCount };
        lock (user)
        {
            var key = InterceptionHelper.Key(req.Intercept, req.InterceptId);
            var daily = user.ResetableData;
            if (daily.InterceptionDamage.TryGetValue(key, out var damage))
            {
                response.Damage = damage;
                int count = Math.Min(req.Count, daily.InterceptionTickets);
                for (int i = 0; i < count; i++)
                {
                    var reward = InterceptionHelper.Clear(user, req.Intercept, req.InterceptId, damage);
                    if (reward == null) break;
                    response.RewardList.Add(reward);
                }
            }
            if (response.RewardList.Count == 0) response.Result = FastClearResult.NoRecordToday;
            else JsonDb.Save();
            response.TicketCount = Math.Max(0, daily.InterceptionTickets);
        }
        await WriteDataAsync(response);
    }
}
