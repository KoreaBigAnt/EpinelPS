using EpinelPS.Data;
using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Character;

[GameRequest("/character/attractive/obtainreward")]
public class ObtainEpReward : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqObtainAttractiveReward req = await ReadData<ReqObtainAttractiveReward>();
        ResObtainAttractiveReward response = new();
        User user = GetUser();

        var level = GameData.Instance.AttractiveLevelReward.Values
            .FirstOrDefault(x => x.AttractiveLevel == req.Lv && x.NameCode == req.NameCode);
        lock (user)
        {
            var bond = user.BondInfo.FirstOrDefault(x => x.NameCode == req.NameCode);
            if (bond != null && level != null && bond.Lv >= req.Lv &&
                !bond.ObtainedRewardLevels.Contains(level.Id) &&
                GameData.Instance.GetRewardTableEntry(level.RewardId) is { } reward)
            {
                response.Reward = RewardUtils.RegisterRewardsForUser(user, reward);
                bond.ObtainedRewardLevels.Add(level.Id);
                JsonDb.Save();
            }
        }
        await WriteDataAsync(response);
    }
}
