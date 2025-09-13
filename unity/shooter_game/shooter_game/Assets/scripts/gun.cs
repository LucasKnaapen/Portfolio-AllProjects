using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class gun : MonoBehaviour
{
    public float fireRate = 1f;
    private float fireCountdown = 0f;

    public GameObject bulletPrefab;
    public Transform firepoint;
    public float bulletSpeed = 5f;
    public int bullets = 30;
    private int bull;

    public TMP_Text bullet;

    private void Start()
    {
        bull = bullets;
    }
    void Update()
    {
        fireCountdown -= Time.deltaTime;
        Debug.Log(bullets);

        if (Input.GetButtonDown("Fire1") && fireCountdown <= 0f && bullets >= 0)
        {
            Shoot();
            CanvasUpdate();
            fireCountdown = 1f / fireRate;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            bullets = bull;
            CanvasUpdate();
        }
    }


    private void CanvasUpdate()
    {
        bullet.text = bullets.ToString();
    }

    void Shoot()
    {
        bullets--;
        GameObject bulletGo = Instantiate(bulletPrefab, firepoint.position, firepoint.rotation);
        Rigidbody rb = bulletGo.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = firepoint.up * bulletSpeed;
                Debug.Log("Bullet instantiated and velocity set.");
            }
        }
    }
}
