using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Intercept;

[GameRequest("/intercept/Anomalous/FastClear")]
public class AnomalousFastClear : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqFastClearInterceptAnomalous req = await ReadData<ReqFastClearInterceptAnomalous>();
        var user = GetUser();
        ResFastClearInterceptAnomalous response = new() { MaxTicketCount = JsonDb.Instance.MaxInterceptionCount };
        lock (user)
        {
            if (user.WeeklyResetableData.AnomalousDamage.TryGetValue(req.InterceptAnomalousId, out var damage))
            {
                response.DamageDealt = damage;
                int count = Math.Min(req.Count, InterceptionHelper.Remaining(user));
                for (int i = 0; i < count; i++)
                {
                    var reward = InterceptionHelper.ClearAnomalous(user, req.InterceptAnomalousId, damage);
                    if (reward == null) break;
                    response.RewardList.Add(reward);
                }
                if (response.RewardList.Count > 0) JsonDb.Save();
            }
            response.TodayRemainingTickets = InterceptionHelper.Remaining(user);
        }
        await WriteDataAsync(response);
    }
}
