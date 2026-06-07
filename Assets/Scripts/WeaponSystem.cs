using System.Collections;
using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    public Camera fpsCam;
    
    [Header("ScriptableObject Bağlantısı")]
    public WeaponData weaponData; 

    [Header("Mermi Yolu Ayarları")]
    public Transform weaponMuzzle; 

    private float nextTimeToFire = 0f;

    void Update()
    {
        if (fpsCam == null) return;

        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / weaponData.fireRate;
            
            try 
            {
                Shoot();
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Silah ateş ederken bir hata oluştu ama döngü kurtarıldı! Hata: " + ex.Message);
            }
        }
    }

    void Shoot()
    {
        RaycastHit hit;
        Vector3 targetPoint;

        // Kameranın tam merkez koordinatları
        Vector3 rayOrigin = fpsCam.transform.position;
        Vector3 rayDirection = fpsCam.transform.forward;

        Vector3 safeStartPoint = rayOrigin + (rayDirection * 0.5f);

        Ray ray = new Ray(safeStartPoint, rayDirection);
        
        if (Physics.Raycast(ray, out hit, weaponData.range))
        {
            targetPoint = hit.point;
            
            Target target = hit.transform.GetComponentInParent<Target>();
            if (target != null)
            {
                target.TakeDamage(weaponData.damage);
            }
        }
        else
        {
            targetPoint = ray.origin + ray.direction * weaponData.range;
        }
        
        if (weaponMuzzle != null && SimplePool.Instance != null)
        {
            try
            {
                StartCoroutine(SpawnBulletTrail(targetPoint));
            }
            catch (System.Exception) { }
        }
    }

    IEnumerator SpawnBulletTrail(Vector3 hitPoint)
    {
        LineRenderer trail = SimplePool.Instance.GetFromPool();

        if (trail != null)
        {
            trail.gameObject.SetActive(true); 
            trail.SetPosition(0, weaponMuzzle.position);
            trail.SetPosition(1, hitPoint);

            yield return new WaitForSeconds(0.03f);

            if (SimplePool.Instance != null && trail != null)
            {
                SimplePool.Instance.ReturnToPool(trail);
            }
        }
    }
}