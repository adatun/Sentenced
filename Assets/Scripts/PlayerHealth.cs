using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Can Ayarları")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("Can Basma (Medkit) Ayarları")]
    public int medkitCount = 3;    
    public float healAmount = 40f;    
    public float healDuration = 2f;    
    
    private bool isHealing = false; 

    [Header("UI Bağlantıları")]
    public GameObject gameOverPanel; 
    public Slider healthSlider; 
    public Text medkitText;           

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateMedkitUI();
    }

    void Update()
    {
        if (isDead) return;
        
        if (Input.GetKeyDown(KeyCode.H) && medkitCount > 0 && !isHealing && currentHealth < maxHealth)
        {
            StartCoroutine(HealOverTime());
        }
    }
    
    System.Collections.IEnumerator HealOverTime()
    {
        isHealing = true;
        medkitCount--;
        UpdateMedkitUI();

        Debug.Log("Can basma başladı...");
        
        float elapsed = 0f;
        float startHealth = currentHealth;
        float targetHealth = Mathf.Min(currentHealth + healAmount, maxHealth); 
        
        while (elapsed < healDuration)
        {
            if (isDead) yield break; 

            elapsed += Time.deltaTime;
            currentHealth = Mathf.Lerp(startHealth, targetHealth, elapsed / healDuration);
            
            if (healthSlider != null)
            {
                healthSlider.value = currentHealth;
            }

            yield return null;
        }

        currentHealth = targetHealth;
        isHealing = false;
        Debug.Log("Can basma tamamlandı! Güncel Can: " + currentHealth);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return; 

        currentHealth -= amount;
        Debug.Log("Oyuncu Hasar Aldı! Kalan Can: " + currentHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }
    
    void UpdateMedkitUI()
    {
        if (medkitText != null)
        {
            medkitText.text = "Medkit: " + medkitCount;
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Oyuncu Öldü! GG WP.");

        if (healthSlider != null)
            healthSlider.value = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}