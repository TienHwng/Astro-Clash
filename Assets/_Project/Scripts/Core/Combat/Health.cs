using Unity.Netcode;
using UnityEngine;

public class Health : NetworkBehaviour, IDamageable {
	public int MaxHealth { get; private set; }
	public NetworkVariable<int> CurrentHealth = new NetworkVariable<int>(
		0,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);
	public bool IsDead => CurrentHealth.Value <= 0;

	// A shield absorbs the next hit completely, then breaks.
	public NetworkVariable<bool> HasShield = new NetworkVariable<bool>(
		false,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);

	// Classic mode: the ship was destroyed and only its pilot is left. The pilot dies to one hit,
	// or rebuilds the ship after MatchRules.PilotRecoverySeconds.
	public NetworkVariable<bool> IsPilot = new NetworkVariable<bool>(
		false,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);
	private float pilotRecoversAt;

	// A freshly spawned (or rebuilt) ship cannot be hurt for a moment, and bullets pass through it.
	public const float SpawnProtectionSeconds = 0.5f;
	private float protectedUntil;
	public bool IsProtected => Time.time < protectedUntil;

	public delegate void HealthChangedDelegate(int currentHealth, int prevHealth);
	public delegate void DiedDelegate(ulong killerId);

	public event HealthChangedDelegate OnHealthChanged;
	public event DiedDelegate OnDied;

	public void Init(int maxHealth) {
		MaxHealth = maxHealth;

		if (!IsServer) return;
		CurrentHealth.Value = MaxHealth;
	}

	public override void OnNetworkSpawn() {
		protectedUntil = Time.time + SpawnProtectionSeconds;
		CurrentHealth.OnValueChanged += HandleHealthChanged;
	}

	public override void OnNetworkDespawn() {
		base.OnNetworkDespawn();
		CurrentHealth.OnValueChanged -= HandleHealthChanged;
	}

	private void HandleHealthChanged(int prev, int current) {
		// Chạy trên mọi client khi máu giảm, nên ai cũng nghe được tiếng trúng đạn
		if (current < prev && AudioManager.Instance != null) AudioManager.Instance.PlayHit(transform.position);
		if (current < prev) PlayHitEffects();

		OnHealthChanged?.Invoke(current, prev);
	}

	private void PlayHitEffects() {
		GameEffects.HitSparks(transform.position);

		ShipNetwork network = GetComponentInParent<ShipNetwork>();
		if (network == null) return;
		GameEffects.FlashSprite(network.BodyRenderer);
		if (network.IsOwner && !network.IsBot) {
			GameEffects.ShakeCamera(0.25f, 0.18f);
			Haptics.Play(Haptics.Strength.Medium);
			HitDirectionIndicator.LocalShipHit(transform.position);
		}
	}

	public void TakeDamage(int amount, ulong dealerId) {
		if (!IsServer || IsDead || IsProtected) return;

		// Any hit, even one a shield blocks, breaks an ArcDash in progress.
		ShipController controller = GetComponent<ShipController>();
		if (controller != null && controller.abilities != null && controller.abilities.arcDash != null) {
			controller.abilities.arcDash.ServerInterrupt();
		}

		if (HasShield.Value) {
			HasShield.Value = false;
			return;
		}

		Debug.Log($"Taking damage: {amount} from dealer {dealerId}");
		int newHealth = VerifyHealth(CurrentHealth.Value - amount);
		CurrentHealth.Value = newHealth;

		if (IsDead) OnDied?.Invoke(dealerId);
	}

	// Server only: the hull is gone, the pilot ejects with 1 health.
	public void EnterPilot() {
		if (!IsServer) return;
		IsPilot.Value = true;
		CurrentHealth.Value = 1;
		pilotRecoversAt = Time.time + MatchRules.PilotRecoverySeconds;
	}

	private void Update() {
		if (!IsServer || !IsSpawned || !IsPilot.Value || IsDead) return;
		if (Time.time < pilotRecoversAt) return;

		// Survived long enough: the ship is rebuilt with full hull.
		IsPilot.Value = false;
		CurrentHealth.Value = MaxHealth;
		protectedUntil = Time.time + SpawnProtectionSeconds;
	}

	public void GrantShield() {
		if (!IsServer || IsDead) return;
		HasShield.Value = true;
	}

	public void Heal(int amount) {
		if (!IsServer || IsDead) return;

		int newHealth = VerifyHealth(CurrentHealth.Value + amount);
		CurrentHealth.Value = newHealth;
	}

	private int VerifyHealth(int health) {
		if (health < 0) health = 0;
		if (health > MaxHealth) health = MaxHealth;
		return health;
	}
}
