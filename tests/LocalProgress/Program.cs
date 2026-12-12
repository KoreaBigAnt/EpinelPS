using EpinelPS.Data;
using EpinelPS.Models;
using EpinelPS.Utils;
using EpinelPS.LobbyServer.Simroom;
using System.Reflection;
using System.Runtime.CompilerServices;

// This isolated process uses synthetic tables only. Do not initialize the server or a save database.
var data = (GameData)RuntimeHelpers.GetUninitializedObject(typeof(GameData));
typeof(GameData).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, data);
foreach (var field in typeof(GameData).GetFields(BindingFlags.Instance | BindingFlags.Public))
    if (field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(Dictionary<,>))
        field.SetValue(data, Activator.CreateInstance(field.FieldType));

void Check(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    Console.WriteLine($"PASS {name}");
}

var user = new User();
T Call<T>(string name, params object[] args) => (T)typeof(User)
    .GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic, args.Select(x => x.GetType()).ToArray())!
    .Invoke(user, args)!;

for (int i = 1; i <= 6; i++)
    user.Characters.Add(new CharacterModel { Csn = i, Level = i <= 4 ? 200 : i == 5 ? 150 : 1 });
Check(!Call<bool>("UpgradeSynchro"), "five level 200 characters required");
Check(Call<bool>("TryRegisterSynchro", 1, 6L) && Call<int>("GetCharacterLevel", 6) == 150, "fifth level applied");
Check(!Call<bool>("TryRegisterSynchro", 2, 6L) && !Call<bool>("TryRegisterSynchro", 2, 1L), "duplicate and standard blocked");
user.Characters[4].Level = 200;
Check(Call<bool>("UpgradeSynchro") && !Call<bool>("UpgradeSynchro") &&
    user.SynchroSlots.Count == 10 && user.SynchroSlots[5].CharacterSerialNumber == 6, "upgrade preserves slots once");
data.LevelData[201] = new() { Gold = 20 };
data.LevelData[202] = new() { Gold = 30 };
user.Currency[CurrencyType.Gold] = 49;
Check(Call<int>("RaiseSynchro", 202) == 0 && user.Currency[CurrencyType.Gold] == 49, "no partial spending");
user.Currency[CurrencyType.Gold] = 50;
Check(Call<int>("RaiseSynchro", 202) == 2 && Call<int>("GetCharacterLevel", 6) == 202 &&
    Call<int>("GetCharacterLevel", 1) == 202 && user.Currency[CurrencyType.Gold] == 0, "shared device level");
for (int i = 1; i <= 3; i++)
{
    data.SimulationRoomChapterTable[i] = new() { DifficultyId = 1, Chapter = i, RewardId = i };
    data.RewardDataRecords[i] = new() { Rewards = [new Reward_Data
        { RewardType = RewardType.Currency, RewardId = (int)CurrencyType.Gold, RewardValue = i }] };
}
SimRoomHelper.SimRoomReceivedReward(user, 1, 2);
Check(user.Currency[CurrencyType.Gold] == 3 && data.RewardDataRecords[1].Rewards[0].RewardValue == 1, "chapter boundary and table isolation");
Check(SimRoomHelper.SimRoomReceivedReward(user, 1, 1) == null &&
    SimRoomHelper.SimRoomReceivedReward(user, 1, 2) == null &&
    SimRoomHelper.SimRoomReceivedReward(user, 1, 9) == null, "repeat and missing chapter rejected");
SimRoomHelper.SimRoomReceivedReward(user, 1, 3);
Check(user.Currency[CurrencyType.Gold] == 6, "incremental payout");
var season = user.ResetableData.SimRoomData.CurrentSeasonData;
season.IsOverclock = true;
season.CurrentSeason = 1;
season.CurrentOptionList = [1, 2];
data.SimulationRoomOcSeasonTable[1] = new() { Id = 1, OverclockLevelGroup = 1 };
data.SimulationRoomOcOptionTable[1] = new() { Id = 1, OptionOverclockLevel = 2 };
data.SimulationRoomOcOptionTable[2] = new() { Id = 2, OptionOverclockLevel = 3 };
data.SimulationRoomOcLevelTable[1] = new() { GroupId = 1, OverclockLevel = 5, RewardId = 1 };
SimRoomHelper.SimRoomOverclockReceivedReward(user);
Check(user.Currency[CurrencyType.Gold] == 7, "combined overclock options");
user.ResetableData.InterceptionTickets = 0;
Check(InterceptionHelper.Clear(user, 1, 10, 1000) == null &&
    user.ResetableData.InterceptionTickets == 0, "no negative tickets");
Check(InterceptionHelper.Key(1, 7) != InterceptionHelper.Key(2, 7), "separate boss records");
