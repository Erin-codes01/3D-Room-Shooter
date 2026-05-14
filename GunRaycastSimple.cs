using UnityEngine;

public class GunRaycastSimple : MonoBehaviour
{
    public Camera fpsCamera;
    public float range = 100f;
    public float damage = 25f;
    public float fireRate = 0.4f;

    public GameObject impactEffect;

    private float nextTimeToFire = 0f;

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.forward, out hit, range))
        {
            EnemyHealthSimple3D enemy = hit.transform.GetComponent<EnemyHealthSimple3D>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            if (impactEffect != null)
            {
                GameObject impact = Instantiate(
                    impactEffect,
                    hit.point,
                    Quaternion.LookRotation(hit.normal)
                );

                Destroy(impact, 1f);
            }
        }
    }
}