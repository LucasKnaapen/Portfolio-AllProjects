using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float sesnX;
    public float sesnY;

    public Transform orientation;

    float xRotation;
    float yRotation;

    private void Start()
    {
/*        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;*/
    }

    private void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * sesnX * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * sesnY * Time.deltaTime;

        yRotation += mouseX;    

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90, 90);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
