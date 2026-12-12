using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character;

[GameRequest("/character/synchrodevice/registoneclick")]
public class SynchroRegisterOneClick : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqSynchroRegisterOneClick req = await ReadData<ReqSynchroRegisterOneClick>();
        User user = GetUser();
        ResSynchroRegisterOneClick response = new();

        user.EnsureSynchroSlots();
        foreach (var requested in req.Slots)
            user.TryRegisterSynchro(requested.Slot, requested.Csn);

        JsonDb.Save();

        foreach (SynchroSlot slot in user.SynchroSlots)
        {
            response.Slots.Add(new NetSynchroSlot() { Slot = slot.Slot, AvailableRegisterAt = slot.AvailableAt, Csn = slot.CharacterSerialNumber });
        }

        foreach (SynchroSlot slot in user.SynchroSlots)
        {
            if (slot.CharacterSerialNumber == 0) continue;
            CharacterModel? character = user.GetCharacterBySerialNumber(slot.CharacterSerialNumber);
            if (character == null) continue;
            response.Characters.Add(new NetUserCharacterDefaultData()
            {
                Csn = character.Csn,
                CostumeId = character.CostumeId,
                Grade = character.Grade,
                Lv = user.GetCharacterLevel(character.Csn),
                Skill1Lv = character.Skill1Lvl,
                Skill2Lv = character.Skill2Lvl,
                Tid = character.Tid,
                UltiSkillLv = character.UltimateLevel
            });
        }

        response.IsSynchro = response.Characters.Count > 0;

        await WriteDataAsync(response);
    }
}
