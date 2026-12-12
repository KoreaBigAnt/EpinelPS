using EpinelPS.Data;
using EpinelPS.Database;
using EpinelPS.Utils;

namespace EpinelPS.LobbyServer.Character.Counsel;

[GameRequest("/character/attractive/present")]
public class Present : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqCharacterPresent req = await ReadData<ReqCharacterPresent>();
        User user = GetUser();

        ResCharacterPresent response = new();

        NetUserAttractiveData? bondInfo = user.BondInfo.FirstOrDefault(x => x.NameCode == req.NameCode);
        if (bondInfo == null || bondInfo.Lv >= user.GetMaxAttractiveLevel(req.NameCode) ||
            req.Items.Count == 0 || req.Items.Any(x => x.Count <= 0) ||
            req.Items.GroupBy(x => x.Tid).Any(g =>
                !GameData.Instance.itemMaterialTable.TryGetValue(g.Key, out var material) ||
                material.ItemSubType != ItemSubType.AttractiveMaterial ||
                g.Sum(x => (long)x.Count) > (user.Items.FirstOrDefault(x => x.ItemType == g.Key)?.Count ?? 0)))
        {
            response.Attractive = bondInfo;
            response.Items.AddRange(NetUtils.GetUserItems(user));
            await WriteDataAsync(response);
            return;
        }

        int totalExpGained = 0;
        CharacterRecord? characterRecord = GameData.Instance.CharacterTable.Values.FirstOrDefault(x => x.NameCode == req.NameCode);

        foreach (NetItemData item in req.Items)
        {
            ItemMaterialRecord? materialInfo = GameData.Instance.itemMaterialTable.GetValueOrDefault(item.Tid);
            if (materialInfo != null && materialInfo.ItemSubType == ItemSubType.AttractiveMaterial)
            {
                int expGained = materialInfo.ItemValue * item.Count;

                if (characterRecord != null)
                {
                    if (materialInfo.MaterialType == MaterialType.Corporation)
                    {
                        string corporation = materialInfo.NameLocalkey?.Split('_').ElementAtOrDefault(2) ?? string.Empty;
                        if (corporation.Equals(characterRecord.Corporation.ToString(), StringComparison.OrdinalIgnoreCase))
                        {
                            expGained *= 5;
                        }
                    }
                    else if (materialInfo.MaterialType == MaterialType.Squad)
                    {
                        string squad = materialInfo.NameLocalkey?.Split('_').ElementAtOrDefault(2) ?? string.Empty;
                        if (squad.Equals(characterRecord.Squad.ToString(), StringComparison.OrdinalIgnoreCase))
                        {
                            expGained *= 3;
                        }
                    }
                }

                totalExpGained += expGained;

                DbItemData? userItem = user.Items.FirstOrDefault(x => x.ItemType == item.Tid);
                if (userItem != null)
                {
                    userItem.Count -= item.Count;
                    if (userItem.Count <= 0)
                    {
                        user.Items.Remove(userItem);
                    }
                }
            }
        }

        response.Attractive = bondInfo;
        response.Exp = BondProgress.Increase(user, GameContext, bondInfo, totalExpGained);
        user.AddTrigger(Trigger.CharacterAttractivePresent, 1);
        response.Items.AddRange(NetUtils.GetUserItems(user));
        JsonDb.Save();
        await WriteDataAsync(response);
    }
}
