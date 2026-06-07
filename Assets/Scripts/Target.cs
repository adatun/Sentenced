using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("Düşman Ayarları")]
    public float health = 50f;

    private bool isDead = false; 

    void Start()
    {
        if (GameEndManager.Instance != null)
        {
            GameEndManager.Instance.RegisterTarget();
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        health -= amount;
        Debug.Log(gameObject.name + " hasar aldı! Kalan Can: " + health);
        
        if (health <= 0f)
        {
            StartCoroutine(DieRoutine());
        }
    }

    IEnumerator DieRoutine()
    {
        if (isDead) yield break;
        isDead = true; 

        Debug.Log(gameObject.name + " Öldü!");
      
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Collider[] childColliders = GetComponentsInChildren<Collider>();
        foreach (var childCol in childColliders)
        {
            childCol.enabled = false;
        }

        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) 
        {
            agent.isStopped = true; 
            agent.enabled = false;   
        }
        
        if (GameEndManager.Instance != null)
        {
            GameEndManager.Instance.TargetDestroyed();
        }

        yield return new WaitForEndOfFrame();

        gameObject.SetActive(false); 
    }
}