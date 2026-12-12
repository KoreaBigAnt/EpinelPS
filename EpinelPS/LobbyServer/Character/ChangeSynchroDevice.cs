using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character;

[GameRequest("/character/SynchroDevice/Change")]
public class ChangeSynchroDevice : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqSynchroChange req = await ReadData<ReqSynchroChange>();
        User user = GetUser();

        ResSynchroChange response = new();

        if (user.UpgradeSynchro() || user.SynchroDeviceUpgraded)
        {
            foreach (var item in user.SynchroStandards())
                response.Characters.Add(new NetUserCharacterData
                {
                    Default = new()
                    {
                        Csn = item.Csn, Tid = item.Tid, Lv = user.GetCharacterLevel(item.Csn),
                        Skill1Lv = item.Skill1Lvl, Skill2Lv = item.Skill2Lvl,
                        UltiSkillLv = item.UltimateLevel, Grade = item.Grade, CostumeId = item.CostumeId
                    },
                    IsSynchro = true
                });
        }

        foreach (SynchroSlot item in user.SynchroSlots)
        {
            response.Slots.Add(new NetSynchroSlot() { Slot = item.Slot, AvailableRegisterAt = item.AvailableAt, Csn = item.CharacterSerialNumber });
        }

        JsonDb.Save();

        await WriteDataAsync(response);
    }
}
