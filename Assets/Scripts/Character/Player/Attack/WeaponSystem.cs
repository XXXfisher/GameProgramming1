using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public Transform weaponSocket;
    public GameObject[] weaponPrefabs;

    private GameObject currentWeapon;
    private int currentIndex = 0;

    public Collider CurrentWeaponCollider { get; private set; }

    void Start()
    {
        EquipWeapon(0);
    }

    public void EquipWeapon(int index)
    {
        if (index < 0 || index >= weaponPrefabs.Length) return;

        // Destroy old weapon
        if (currentWeapon != null)
            Destroy(currentWeapon);

        // Spawn new weapon
        currentWeapon = Instantiate(weaponPrefabs[index], weaponSocket);
        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;

        // Cache collider
        CurrentWeaponCollider = currentWeapon.GetComponentInChildren<Collider>();
        if (CurrentWeaponCollider != null)
            CurrentWeaponCollider.enabled = false;

        currentIndex = index;
    }

    public void NextWeapon()
    {
        int next = (currentIndex + 1) % weaponPrefabs.Length;
        EquipWeapon(next);
    }
}
