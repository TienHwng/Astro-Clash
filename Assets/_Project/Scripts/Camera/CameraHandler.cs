using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class CameraHandler : MonoBehaviour
{
    public static CameraHandler Instance { get; private set; }
    [Title("Modules")]
    public CinemachineCamera vcam;

    // Zoom out a little when the followed ship flies fast, so you can see what is coming.
    private const float MaxExtraZoom = 2.5f;
    private const float SlowSpeed = 4f;
    private const float FastSpeed = 18f;
    private const float ZoomSmoothing = 2.5f;

    private float baseSize;
    private Transform spectated;
    private ulong lastKillerId = ulong.MaxValue;

    // The name of the ship being watched while you have no ship of your own, or null.
    public string SpectatingName { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (vcam != null) baseSize = vcam.Lens.OrthographicSize;
        MatchManager.KillHappened += RememberKiller;
    }

    private void OnDestroy()
    {
        MatchManager.KillHappened -= RememberKiller;
        if (Instance == this) Instance = null;
    }

    public void SetTarget(Transform target)
    {
        if (vcam == null) return;
        vcam.Follow = target;
        vcam.LookAt = target;
    }

    private void RememberKiller(ulong killerId, ulong victimId, KillKind kind)
    {
        NetworkManager nm = NetworkManager.Singleton;
        if (nm != null && victimId == nm.LocalClientId && !Bots.IsBot(victimId)) lastKillerId = killerId;
    }

    private void LateUpdate()
    {
        if (vcam == null) return;

        ShipNetwork local = LocalShip();
        if (local != null)
        {
            SpectatingName = null;
            spectated = null;
        }
        else
        {
            Spectate();
        }

        UpdateZoom(local != null ? local.transform : spectated);
    }

    private static ShipNetwork LocalShip()
    {
        NetworkManager nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return null;
        return nm.LocalClient.PlayerObject.GetComponent<ShipNetwork>();
    }

    // With no ship (waiting to respawn, or out of the round), follow someone still flying:
    // whoever took you out if they are alive, otherwise any ship.
    private void Spectate()
    {
        if (spectated != null && spectated.gameObject.activeInHierarchy) return;

        ShipNetwork pick = null;
        foreach (ShipNetwork ship in FindObjectsByType<ShipNetwork>(FindObjectsSortMode.None))
        {
            if (!ship.IsSpawned) continue;
            if (ship.PlayerId == lastKillerId) { pick = ship; break; }
            if (pick == null) pick = ship;
        }

        spectated = pick != null ? pick.transform : null;
        SpectatingName = pick != null ? pick.PlayerName : null;
        if (spectated != null) SetTarget(spectated);
    }

    private void UpdateZoom(Transform followed)
    {
        float speed = 0f;
        if (followed != null)
        {
            Rigidbody2D body = followed.GetComponent<Rigidbody2D>();
            if (body != null) speed = body.linearVelocity.magnitude;
        }

        float target = baseSize + MaxExtraZoom * Mathf.Clamp01((speed - SlowSpeed) / (FastSpeed - SlowSpeed));
        LensSettings lens = vcam.Lens;
        lens.OrthographicSize = Mathf.Lerp(lens.OrthographicSize, target, 1f - Mathf.Exp(-ZoomSmoothing * Time.deltaTime));
        vcam.Lens = lens;
    }
}
