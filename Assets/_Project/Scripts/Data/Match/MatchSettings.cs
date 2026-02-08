using UnityEngine;

[CreateAssetMenu(fileName = "MatchSettings", menuName = "Scriptable Objects/Match Settings")]
public class MatchSettings : ScriptableObject
{
    public int maxPlayers = 6;
    public int scoreToWin = 5;
}
