using UnityEngine;

// How much XP a finished match gives and how much each pilot rank needs. PilotCareer reads it from
// Resources/CareerSettings; without that asset it uses the defaults below, so the game works either way.
// To tune: Create > Scriptable Objects/Career Settings, name it CareerSettings, put it in a Resources folder.
[CreateAssetMenu(fileName = "CareerSettings", menuName = "Scriptable Objects/Career Settings", order = 10)]
public class CareerSettingsSO : ScriptableObject {
	[Header("XP for one finished match")]
	public int matchXp = 40;           // for playing a match to the end
	public int killXp = 15;            // per takedown
	public int winXp = 60;             // for winning the match
	public int titleXp = 20;           // for earning a title better than ROOKIE (SHARPSHOOTER, HUNTER...)
	public int dailyBonusXp = 100;     // the first finished match of each day

	[Header("Ranks")]
	[Tooltip("Total XP needed for each rank, lowest first. The first entry must be 0. " +
		"The first match of the day (match + daily bonus) is enough for the second rank, so a new player ranks up at once.")]
	public int[] rankXp = { 0, 100, 400, 900, 1700, 2900, 4800 };

	[Header("Match history kept on this device")]
	public int historyLength = 20;
}
