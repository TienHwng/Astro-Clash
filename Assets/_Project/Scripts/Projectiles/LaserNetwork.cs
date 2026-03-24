using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public class LaserNetwork : ProjectileBase {
    [SerializeField] private LaserStatsSO stats;
    [SerializeField] private Transform beamVisual;
    private LineRenderer line;
    private float originalScaleY;
    private Transform firePoint; // reference to ship's firePoint
    private bool fired = false;

    protected override void Awake() {
        base.Awake();
        line = GetComponent<LineRenderer>();
    }

    public override void OnNetworkSpawn() {
        if (beamVisual != null)
			originalScaleY = beamVisual.localScale.y;
        if (stats != null) {
            lifetime = stats.lifetime;
            damageAmount = stats.damageAmount;
        }
        if (IsServer) Invoke(nameof(Despawn), stats.delay + stats.lifetime);
    }

    // Called from ShipCombat to pass firePoint reference
    public void SetFirePoint(Transform fp) {
        firePoint = fp;
    }

    public override void Init(Vector2 targetPosition, ulong ownerId) {
        base.Init(targetPosition, ownerId);
    }

    protected override void ApplyMovement() {
        // Laser uses RaycastHit2D instead of Rigidbody2D
    }

    private void Update() {
        // During chargeup, follow the firePoint
        if (fired || firePoint == null) return;
        transform.position = firePoint.position;

        // Update direction based on ship rotation
        direction = firePoint.up; // assumes firePoint.up points forward
        if (beamVisual != null) {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            beamVisual.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    [ClientRpc]
    public override void InitClientRpc(Vector2 dir, ulong ownerId) {
        this.direction = dir;
        this.ownerId = ownerId;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        if (beamVisual != null)
            beamVisual.rotation = Quaternion.Euler(0f, 0f, angle);
        StartCoroutine(Chargeup());
    }

    private IEnumerator Chargeup() {
        yield return new WaitForSeconds(stats.delay);
        Firelaser();
    }

    private void Firelaser() {
        if (!NetworkObject.IsSpawned) {
            Debug.LogWarning("Laser tried to fire after despawn!");
            return;
        }

        fired = true; // detach from ship, lock in place
        firePoint = null;

        Vector2 start = transform.position;
        RaycastHit2D hit = Physics2D.Raycast(start, direction, stats.maxDistance);
        Vector2 end = hit.collider != null ? hit.point : start + direction * stats.maxDistance;

        if (line != null) {
            line.enabled = true;
            line.positionCount = 2;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
        }

        float beamLength = Vector2.Distance(start, end);
        if (beamVisual != null) {
            beamVisual.localScale = new Vector3(beamLength, originalScaleY, 1f);
        }

        if (IsServer && hit.collider != null) {
			DamageOnly(hit.collider);
        }
    }

    private void DamageOnly(Collider2D collider) {
        if (collider.TryGetComponent<IDamageable>(out var damageable)) {
            damageable.TakeDamage(damageAmount, ownerId);
        }
        if (collider.TryGetComponent<ShipNetwork>(out var network)) {
            network.ServerSyncPlayerSnapshot();
        }
    }

    protected override void OnHitEffects() { }
    protected override void OnCollisionEnter2D(Collision2D collision) { }
    protected override void OnTriggerEnter2D(Collider2D collider) { }
    public float GetDelay() => stats != null ? stats.delay : 0f;
}
