using EpinelPS.Database;

namespace EpinelPS.LobbyServer.Character;

[GameRequest("/character/SynchroDevice/Regist")]
public class RegisterSynchroDevice : LobbyMessage
{
    protected override async Task HandleAsync()
    {
        ReqSynchroRegister req = await ReadData<ReqSynchroRegister>();
        User user = GetUser();
        ResSynchroRegister response = new();
        if (user.TryRegisterSynchro(req.Slot, req.Csn))
        {
            var targetCharacter = user.GetCharacterBySerialNumber(req.Csn)!;
            var item = user.SynchroSlots.First(x => x.Slot == req.Slot);
            response.IsSynchro = true;
            response.Character = new NetUserCharacterDefaultData()
            {
                Csn = item.CharacterSerialNumber,
                CostumeId = targetCharacter.CostumeId,
                Grade = targetCharacter.Grade,
                Lv = user.GetCharacterLevel(targetCharacter.Csn),
                Skill1Lv = targetCharacter.Skill1Lvl,
                Skill2Lv = targetCharacter.Skill2Lvl,
                Tid = targetCharacter.Tid,
                UltiSkillLv = targetCharacter.UltimateLevel
            };
            response.Slot = new NetSynchroSlot() { AvailableRegisterAt = item.AvailableAt, Csn = item.CharacterSerialNumber, Slot = item.Slot };
            JsonDb.Save();
        }
        await WriteDataAsync(response);
    }
}
