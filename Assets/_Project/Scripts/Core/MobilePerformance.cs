using UnityEngine;

public class MobilePerformance : MonoBehaviour
{
    private void Awake()
    {
        // The frame-rate cap is now a player setting (30 / 60 / 120).
        GameSettings.Apply();
    }
}