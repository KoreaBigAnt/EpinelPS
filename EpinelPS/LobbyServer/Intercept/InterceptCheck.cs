using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Intercept;

[GameRequest("/intercept/check")]
public class CheckClearInterceptToday : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqCheckClearInterceptToday req = await ReadData<ReqCheckClearInterceptToday>();
        var user = GetUser();
        var key = InterceptionHelper.Key(req.InterceptType, req.InterceptId);
        ResCheckClearInterceptToday response = new()
        {
            Clear = user.ResetableData.InterceptionDamage.TryGetValue(key, out var damage),
            Damage = damage
        };
        await WriteDataAsync(response);
    }
}
