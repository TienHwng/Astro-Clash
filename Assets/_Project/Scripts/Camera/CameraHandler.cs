using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class CameraHandler : MonoBehaviour
{
    public static CameraHandler Instance { get; private set; }
    [Title("Modules")]
    public CinemachineCamera vcam;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // public void Init(CinemachineCamera vcam)
    // {
    //     this.vcam = vcam;
    // }

    // public void ResetCameraPivot()
    // {
    //     if (vcam == null) return;
    //     vcam.Follow = cameraPivot;
    //     vcam.LookAt = cameraPivot;

    //     cameraPivot.localPosition = Vector3.zero;
    // }
    public void SetTarget(Transform target)
    {
        if (vcam == null) return;
        vcam.Follow = target;
        vcam.LookAt = target;
    }

}
