using EpinelPS.Data;
using EpinelPS.Database;

namespace EpinelPS.Utils;

public static class InterceptionHelper
{
    public static string Key(int type, int id) => $"{type}:{id}";

    public static NetInterceptSingleBattleReward? Clear(User user, int type, int id, long damage)
    {
        var daily = user.ResetableData;
        if (daily.InterceptionTickets <= 0 || damage < 0) return null;

        var data = GameData.Instance;
        NetInterceptSingleBattleReward? result;
        if (type is 0 or 1 && data.InterceptNormal.TryGetValue(id, out var normal))
            result = Grant(user, damage, normal.ConditionRewardGroup, [normal.PercentConditionRewardGroup]);
        else if (type == 2 && data.InterceptSpecial.TryGetValue(id, out var special))
            result = Grant(user, damage, special.ConditionRewardGroup, [special.PercentConditionRewardGroup]);
        else
            return null;

        if (result is null) return null;
        daily.InterceptionTickets--;
        var key = Key(type, id);
        daily.InterceptionDamage[key] = Math.Max(damage, daily.InterceptionDamage.GetValueOrDefault(key));
        user.AddTrigger(Trigger.InterceptClear, 1);
        return result;
    }

    public static InterceptAnomalousManagerRecord_Raw? Manager()
    {
        var now = DateTime.UtcNow;
        var managers = GameData.Instance.AnomalousManagers.Values;
        return managers.Where(x => x.StartDate <= now && now < x.EndDate)
            .MaxBy(x => x.StartDate) ?? managers.MaxBy(x => x.StartDate);
    }

    public static bool Available(int id) =>
        GameData.Instance.AnomalousBosses.TryGetValue(id, out var boss)
        && boss.Group == Manager()?.Group;

    public static int Remaining(User user) => Math.Max(0,
        JsonDb.Instance.MaxInterceptionCount - user.ResetableData.AnomalousAttempts);

    public static NetInterceptSingleBattleReward? ClearAnomalous(User user, int id, long damage)
    {
        if (!Available(id) || Remaining(user) == 0 || damage < 0) return null;
        var boss = GameData.Instance.AnomalousBosses[id];
        var result = Grant(user, damage, boss.ConditionRewardGroup,
            (boss.PercentConditionRewardGroups ?? []).Select(x => x.PercentConditionRewardGroup));
        if (result is null) return null;

        user.ResetableData.AnomalousAttempts++;
        user.ResetableData.ActiveAnomalousBoss = null;
        var records = user.WeeklyResetableData.AnomalousDamage;
        records[id] = Math.Max(damage, records.GetValueOrDefault(id));
        user.AddTrigger(Trigger.InterceptClear, 1);
        return result;
    }

    private static NetInterceptSingleBattleReward? Grant(User user, long damage, int group, IEnumerable<int> bonuses)
    {
        var data = GameData.Instance;
        var reward = data.GetRewardTableEntry(data.GetConditionReward(group, damage));
        if (reward is null) return null;

        NetInterceptSingleBattleReward result = new()
        {
            Reward = RewardUtils.RegisterRewardsForUser(user, reward),
            BonusReward = new()
        };
        foreach (var bonus in bonuses.Where(x => x > 0))
        {
            var extra = data.GetRewardTableEntry(data.GetConditionReward(bonus, damage));
            if (extra != null) result.BonusReward.MergeFrom(RewardUtils.RegisterRewardsForUser(user, extra));
        }
        return result;
    }
}
