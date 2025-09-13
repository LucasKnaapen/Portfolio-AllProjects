using UnityEngine;

public class mouseSwitchingGuns : MonoBehaviour
{
    [SerializeField] private Transform gunholder;
    private int currentIndex = 0;

    // This will control whether weapon switching is allowed
    private bool loadoutIsReady = false;

    public void EnableWeaponSwitching(bool enable)
    {
        loadoutIsReady = enable;
    }

    void Start()
    {
        if (loadoutIsReady)
            ActivateWeapon(currentIndex);
    }

    void Update()
    {
        if (!loadoutIsReady) return;

        if (gunholder == null || gunholder.childCount == 0) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll > 0f)
        {
            currentIndex = (currentIndex + 1) % gunholder.childCount;
            ActivateWeapon(currentIndex);
        }
        else if (scroll < 0f)
        {
            currentIndex = (currentIndex - 1 + gunholder.childCount) % gunholder.childCount;
            ActivateWeapon(currentIndex);
        }
    }

    private void ActivateWeapon(int indexToActivate)
    {
        for (int i = 0; i < gunholder.childCount; i++)
        {
            gunholder.GetChild(i).gameObject.SetActive(i == indexToActivate);
        }
    }
}
