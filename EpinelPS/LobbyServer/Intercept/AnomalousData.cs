using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Intercept;

[GameRequest("/intercept/Anomalous/Data")]
public class GetAnomalousData : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqInterceptAnomalousData req = await ReadData<ReqInterceptAnomalousData>();
        var user = GetUser();
        var weekly = user.WeeklyResetableData;
        ResInterceptAnomalousData response = new()
        {
            InterceptAnomalousManagerId = InterceptionHelper.Manager()?.Id ?? 101,
            LastEnteredInterceptAnomalousOrder = weekly.LastAnomalousOrder,
            TodayRemainingTickets = InterceptionHelper.Remaining(user),
            MaxTicketCount = JsonDb.Instance.MaxInterceptionCount
        };
        foreach (var (id, damage) in weekly.AnomalousDamage)
            response.ThisWeekClearData.Add(new ResInterceptAnomalousData.Types.ClearData
            {
                InterceptAnomalousId = id,
                MaxDamageDealt = damage
            });
        await WriteDataAsync(response);
    }
}
