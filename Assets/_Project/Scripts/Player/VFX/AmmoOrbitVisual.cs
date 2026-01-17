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
        bullets = new Transform[transform.childCount];
        for (int i = 0; i < bullets.Length; i++)
            bullets[i] = transform.GetChild(i);

        player.GetComponent<PlayerController>().combat.Ammo.OnValueChanged += OnAmmoChanged;
    }

    private void Update()
    {
        currentAngle += rotateSpeed * Time.deltaTime;

        int count = player.GetComponent<PlayerController>().combat.Ammo.Value;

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
