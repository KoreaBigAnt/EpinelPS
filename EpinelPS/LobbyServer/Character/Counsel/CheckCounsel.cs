namespace EpinelPS.LobbyServer.Character.Counsel;

[GameRequest("/character/counsel/check")]
public class CheckCounsel : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        var req = await ReadData<ReqCounseledBefore>();
        await WriteDataAsync(new ResCounseledBefore
        {
            IsCounseledBefore = GetUser().BondInfo.Any(b => b.CounselDialogCompleteIds.Contains(req.CounselTid))
        });
    }
}
