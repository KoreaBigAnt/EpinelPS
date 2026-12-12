using EpinelPS.Data;
using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character.Counsel;

internal static class BondProgress
{
    public static NetUserAttractiveData Counsel(User user, int nameCode)
    {
        var bond = user.BondInfo.FirstOrDefault(x => x.NameCode == nameCode);
        if (bond == null)
        {
            bond = new() { NameCode = nameCode, Lv = 1 };
            user.BondInfo.Add(bond);
        }
        bond.CounseledCount++;
        bond.CanCounselToday = true;
        user.AddTrigger(Trigger.CharacterCounsel, 1);
        return bond;
    }

    public static NetIncreaseExpData Increase(User user, GameContext context, NetUserAttractiveData bond, int amount)
    {
        int cap = user.GetMaxAttractiveLevel(bond.NameCode);
        var result = new NetIncreaseExpData
        {
            NameCode = bond.NameCode, BeforeLv = bond.Lv, BeforeExp = bond.Exp
        };
        while (bond.Lv < cap && amount > 0)
        {
            var level = GameData.Instance.AttractiveLevelTable.Values.FirstOrDefault(x => x.AttractiveLevel == bond.Lv);
            if (level == null || level.AttractivePoint <= 0) break;
            int gain = Math.Min(amount, Math.Max(0, level.AttractivePoint - bond.Exp));
            bond.Exp += gain;
            result.GainExp += gain;
            amount -= gain;
            if (bond.Exp < level.AttractivePoint) break;
            bond.Exp -= level.AttractivePoint;
            bond.Lv++;
        }
        if (bond.Lv > result.BeforeLv)
            user.AddTrigger(Trigger.CharacterAttractiveLevel, bond.Lv, bond.NameCode);
        if (bond.Lv >= cap && !context.Triggers.Any(t => t.UserId == user.ID &&
            t.Type == Trigger.CharacterAttractiveLevelMax && t.ConditionId == bond.NameCode))
            user.AddTrigger(Trigger.CharacterAttractiveLevelMax, bond.Lv, bond.NameCode);

        result.CurrentLv = bond.Lv;
        result.CurrentExp = bond.Exp;
        return result;
    }
}
