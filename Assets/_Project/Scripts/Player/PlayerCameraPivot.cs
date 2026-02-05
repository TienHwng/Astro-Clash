using UnityEngine;

public class PlayerCameraPivot : MonoBehaviour
{
    [Title("Modules")]
    [SerializeField] private Transform cameraPivot;
    private Vector2 pivotPosition;
    private bool isPivotSet = false;
    public void ResetCameraPivot()
    {
        if (cameraPivot == null) return;
        cameraPivot.localPosition = Vector3.zero;
        isPivotSet = false;
    }
    public void SetCameraPivot (Vector2 position)
    {
        if (cameraPivot == null) return;
        pivotPosition = position;
        isPivotSet = true;
    }
    public void Tick()
    {
        if (cameraPivot == null) return;
        if (!isPivotSet) return;
        cameraPivot.position = pivotPosition;
    }
}
