using UnityEngine;
using UnityEngine.AI; 

public class EnemyAI : MonoBehaviour
{
    [Header("Düşman Ayarları")]
    public float attackRange = 10f;    
    public float fireRate = 1f;        
    public float damage = 10f;         
    
    [Range(0f, 0.2f)]
    public float bulletSpread = 0.05f; 

    [Header("Görüş / Uyanma Menzili")]
    public float chaseRange = 20f;     
    private bool isAggressive = false; 

    [Header("Gerekli Bağlantılar")]
    public Transform enemyMuzzle;      
    public Transform weaponModel;       

    [Header("Sekme (Recoil) Ayarları")]
    public float kickBackAmount = 0.2f; 
    public float kickUpAmount = 5f;     
    public float returnSpeed = 10f;     

    private Transform player;
    private float nextTimeToFire = 0f;
    private Vector3 weaponOriginalPosition;
    private Quaternion weaponOriginalRotation;

    private NavMeshAgent agent; 

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        if (weaponModel != null)
        {
            weaponOriginalPosition = weaponModel.localPosition;
            weaponOriginalRotation = weaponModel.localRotation;
        }
    }

    void Update()
    {
        if (player == null) return;

        if (weaponModel != null)
        {
            weaponModel.localPosition = Vector3.Lerp(weaponModel.localPosition, weaponOriginalPosition, Time.deltaTime * returnSpeed);
            weaponModel.localRotation = Quaternion.Lerp(weaponModel.localRotation, weaponOriginalRotation, Time.deltaTime * returnSpeed);
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (!isAggressive && distanceToPlayer <= chaseRange)
        {
            isAggressive = true;
            Debug.Log(gameObject.name + " OYUNCUYU FARK ETTİ!");
        }

        if (!isAggressive) return;

        Vector3 targetDirection = player.position - transform.position;
        targetDirection.y = 0; 
        if (targetDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(targetDirection);
        }
        
        if (distanceToPlayer > attackRange)
        {
            if (agent != null)
            {
                agent.SetDestination(player.position);
            }
        }
        else
        {
            if (agent != null)
            {
                agent.ResetPath();
            }

            if (Time.time >= nextTimeToFire)
            {
                nextTimeToFire = Time.time + 1f / fireRate;
                EnemyShoot();
            }
        }
    }

    void EnemyShoot()
    {
        if (weaponModel != null)
        {
            weaponModel.localPosition -= Vector3.forward * kickBackAmount;
            weaponModel.localRotation *= Quaternion.Euler(-kickUpAmount, 0f, 0f);
        }

        Vector3 directionToPlayer = (player.position - enemyMuzzle.position).normalized;
        directionToPlayer.x += Random.Range(-bulletSpread, bulletSpread);
        directionToPlayer.y += Random.Range(-bulletSpread, bulletSpread);
        directionToPlayer.z += Random.Range(-bulletSpread, bulletSpread);
        directionToPlayer.Normalize();

        RaycastHit hit;
        Vector3 targetPoint = enemyMuzzle.position + directionToPlayer * attackRange;

        if (Physics.Raycast(enemyMuzzle.position, directionToPlayer, out hit, attackRange))
        {
            targetPoint = hit.point;

            if (hit.transform.CompareTag("Player"))
            {
                PlayerHealth playerHealth = hit.transform.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
            }
        }

        if (enemyMuzzle != null && SimplePool.Instance != null)
        {
            StartCoroutine(SpawnEnemyBulletTrail(targetPoint));
        }
    }

    System.Collections.IEnumerator SpawnEnemyBulletTrail(Vector3 hitPoint)
    {
        LineRenderer trail = SimplePool.Instance.GetFromPool();
        if (trail != null)
        {
            trail.SetPosition(0, enemyMuzzle.position);
            trail.SetPosition(1, hitPoint);
            yield return new WaitForSeconds(0.03f);
            SimplePool.Instance.ReturnToPool(trail);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}