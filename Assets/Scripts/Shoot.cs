using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    public Transform BulletSpawn;
    public GameObject bulletPrefab;
    public float bulletSpeed = 50;

    public AudioSource audioSource;  
    public AudioClip shootSound;      

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            var bullet = Instantiate(bulletPrefab, BulletSpawn.position, BulletSpawn.rotation);
            bullet.GetComponent<Rigidbody>().linearVelocity = BulletSpawn.forward * bulletSpeed;

            audioSource.PlayOneShot(shootSound);
        }
    }
}