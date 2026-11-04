using UnityEngine;
using Unity.Netcode;

public class AmmoOrbitVisual : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Transform player;
    //[SerializeField] PlayerWeapon weapon;

    [Header("Orbit")]
    [SerializeField] float radius = 0.6f;
    [SerializeField] float rotateSpeed = 180f; // deg/sec

    Transform[] bullets;
    float currentAngle;

    public void Awake()
    {
        // The prefab has three bullet icons; copy the first one until there is one per bullet the ship can hold.
        ShipController controller = player.GetComponent<ShipController>();
        int maxAmmo = controller != null && controller.stats != null ? controller.stats.maxAmmo : transform.childCount;
        while (transform.childCount > 0 && transform.childCount < maxAmmo)
            Instantiate(transform.GetChild(0).gameObject, transform);

        bullets = new Transform[transform.childCount];
        for (int i = 0; i < bullets.Length; i++)
            bullets[i] = transform.GetChild(i);

        player.GetComponent<ShipController>().combat.Ammo.OnValueChanged += OnAmmoChanged;
    }

    private void Update()
    {
        currentAngle += rotateSpeed * Time.deltaTime;

        int count = player.GetComponent<ShipController>().combat.Ammo.Value;

        for (int i = 0; i < bullets.Length; i++)
        {
            if (i >= count) continue;

            float angle = currentAngle + (360f / bullets.Length) * i;
            Vector3 offset = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            ) * radius;

            bullets[i].position = player.position + offset;
        }
    }

    private void OnAmmoChanged(int oldValue, int newValue)
    {
        for (int i = 0; i < bullets.Length; i++)
            bullets[i].gameObject.SetActive(i < newValue);
    }
}
