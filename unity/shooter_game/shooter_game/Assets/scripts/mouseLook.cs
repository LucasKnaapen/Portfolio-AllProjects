using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float sensitivityX = 2.0f;  // Sensitiviteit voor X-as (rotatie links/rechts)
    public float sensitivityY = 2.0f;  // Sensitiviteit voor Y-as (rotatie omhoog/omlaag)
    public float minimumY = -60f;      // Minimaal bereik voor verticale rotatie
    public float maximumY = 60f;       // Maximaal bereik voor verticale rotatie

    private float rotationX = 0f;
    private float rotationY = 0f;

    private void Start()
    {
/*        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;*/
    }

    void Update()
    {
        // Verkrijg muisbeweging
        rotationX += Input.GetAxis("Mouse X") * sensitivityX;  // Rotatie langs de X-as
        rotationY -= Input.GetAxis("Mouse Y") * sensitivityY;  // Rotatie langs de Y-as

        // Beperk verticale rotatie (up/down) om de camera niet te ver omhoog of omlaag te laten draaien
        rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);

        // Pas de rotatie van de camera toe
        transform.localRotation = Quaternion.Euler(rotationY, rotationX, 0);
    }
}
