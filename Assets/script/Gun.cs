using UnityEngine;
using System.Collections;


public class Gun : MonoBehaviour
{
    public float reloadTime = 2.5f;
    public float fireRate = 0.6f;
    public int magSize = 7;

    public GameObject bullet;
    public Transform BulletSpawnPoint;

    private int currentAmmo;
    private bool isReloading = false;
    private float nextTimeToFire = 0f;

    private Quaternion initalRotation;
    private Vector3 initalPosition;
    private Vector3 reloadRotationOffset = new Vector3(66, 50, 50);

    void Start()
    {
        currentAmmo = magSize;
        initalRotation = transform.localRotation;
        initalPosition = transform.localPosition;
    }

    void Shoot()
    {
        if (isReloading) return;
        if (Time.time < nextTimeToFire) return;

        if(currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        nextTimeToFire = Time.time + fireRate;
        currentAmmo --;

        Instantiate(bullet, BulletSpawnPoint.position, BulletSpawnPoint.rotation);
    }

    IEnumerator Reload()
    {
        isReloading = true;

        Quaternion targetrotation = Quaternion.Euler(initalRotation.eulerAngles + reloadRotationOffset);
    }
}
