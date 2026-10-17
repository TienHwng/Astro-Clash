using UnityEngine;

public class MobilePerformance : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 60;
    }
}