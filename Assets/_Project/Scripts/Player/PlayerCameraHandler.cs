using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class PlayerCameraHandler : MonoBehaviour
{
    [Title("Modules")]
    [SerializeField] private Transform cameraPivot;

    public CinemachineCamera vcam;

    public void Init(CinemachineCamera vcam)
    {
        //this.vcam = vcam;
    }

    public void ResetCameraPivot()
    {
        if (vcam == null) return;
        vcam.Follow = cameraPivot;
        vcam.LookAt = cameraPivot;

        cameraPivot.localPosition = Vector3.zero;
    }

    public void SetPivotPosition(Vector3 position)
    {
        if (vcam == null) return;
        cameraPivot.position = position;
    }

    public void SetCameraTarget(Transform target)
    {
        if (vcam == null) return;

        vcam.Follow = target;
        vcam.LookAt = target;
    }
}
