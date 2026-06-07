using UnityEngine;

public class GameEndManager : MonoBehaviour
{
    public static GameEndManager Instance;

    [Header("Oyun Sonu UI Paneli")]
    public GameObject victoryPanel;
    
    private int totalTargets = 0; 

    void Awake()
    {
        Instance = this;
    
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void RegisterTarget()
    {
        totalTargets++;
        Debug.Log("Yeni hedef sisteme kaydoldu. Toplam Hedef: " + totalTargets);
    }
    
    public void TargetDestroyed()
    {
        totalTargets--;
        Debug.Log("Bir hedef vuruldu! Kalan Hedef Sayısı: " + totalTargets);

        
        if (totalTargets <= 0)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        Debug.Log("Tebrikler Kuzen, Görev Tamamlandı!");
        
        if (victoryPanel != null)
            victoryPanel.SetActive(true); 

        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
    }
}