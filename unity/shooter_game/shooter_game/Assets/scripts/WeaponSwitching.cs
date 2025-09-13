using System;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSwitching : MonoBehaviour
{
    private bool rifleSelected = false;
    private bool pistolSelected = false;
    private bool knifeSelected = false;

    [SerializeField] private Transform gunholder;
    [SerializeField] private Transform camPlayer;
    [SerializeField] private Transform camCanvas;
    [SerializeField] private Transform canvas;

    [SerializeField] private mouseSwitchingGuns weaponSwitcherScript;

    [Header("Display Images per Category")]
    [SerializeField] private Image selectedRifleImage;
    [SerializeField] private Image selectedPistolImage;
    [Header("canvas")]
    [SerializeField] private GameObject canvass;



    // New ActivateWeapon method that accepts a sprite from the button clicked
    private void ActivateWeapon(string categoryName, int index, Sprite previewSprite)
    {
        Transform category = gunholder.Find(categoryName);

        if (category == null)
        {
            Debug.LogWarning($"Category '{categoryName}' not found.");
            return;
        }

        if (index < 0 || index >= category.childCount)
        {
            Debug.LogWarning($"Invalid index {index} for category '{categoryName}'.");
            return;
        }

        // Deactivate all weapons in the category
        for (int i = 0; i < category.childCount; i++)
        {
            category.GetChild(i).gameObject.SetActive(false);
        }

        // Activate the selected weapon GameObject
        category.GetChild(index).gameObject.SetActive(true);

        // Set preview image from the sprite passed in
        switch (categoryName)
        {
            case "Rifle":
                selectedRifleImage.sprite = previewSprite;
                rifleSelected = true;
                break;
            case "Pistol":
                selectedPistolImage.sprite = previewSprite;
                pistolSelected = true;
                break;
        }
    }

    // Public methods to be linked to buttons in inspector:
    // Pass sprite from the button image via the inspector or code

    public void ActivateRifle1(Sprite previewSprite) => ActivateWeapon("Rifle", 0, previewSprite);
    public void ActivateRifle2(Sprite previewSprite) => ActivateWeapon("Rifle", 1, previewSprite);
    public void ActivateRifle3(Sprite previewSprite) => ActivateWeapon("Rifle", 2, previewSprite);

    public void ActivatePistol1(Sprite previewSprite) => ActivateWeapon("Pistol", 0, previewSprite);
    public void ActivatePistol2(Sprite previewSprite) => ActivateWeapon("Pistol", 1, previewSprite);
    public void ActivatePistol3(Sprite previewSprite) => ActivateWeapon("Pistol", 2, previewSprite);



    public void SafeLoudaut()
    {
        if (!rifleSelected || !pistolSelected)
        {
            Debug.LogWarning("You must select a Rifle and Pistol before saving the loadout.");
            return;
        }
        canvass.SetActive(true);

        Camera rend = camPlayer.GetComponent<Camera>();
        if (rend != null)
            rend.enabled = true;

        if (weaponSwitcherScript != null)
            weaponSwitcherScript.EnableWeaponSwitching(true);

        canvas.gameObject.SetActive(false);
        camCanvas.gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }
}
