using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // UI elemanları için zorunlu

public class MenuManager : MonoBehaviour
{
    [Header("Oyun İçi Duraklatma (Pause) Ayarları")]
    public GameObject pauseMenuPanel; 
    private bool isPaused = false;

    [Header("Hassasiyet (Sensitivity) Ayarları")]
    public Slider mainMenuSensSlider; 
    public Slider pauseMenuSensSlider; 
    void Start()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
        
        float savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 200f);
        
        if (mainMenuSensSlider != null)
        {
            mainMenuSensSlider.value = savedSensitivity;
            mainMenuSensSlider.onValueChanged.AddListener(SetSensitivity);
        }

        if (pauseMenuSensSlider != null)
        {
            pauseMenuSensSlider.value = savedSensitivity;
            pauseMenuSensSlider.onValueChanged.AddListener(SetSensitivity);
        }
    }

    void Update()
    {
        if (pauseMenuPanel != null && Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", value);
        PlayerPrefs.Save(); 
        Debug.Log("Yeni Hassasiyet Kaydedildi: " + value);
    }

    public void PauseGame()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true); 
        Time.timeScale = 0f;            
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenuPanel.SetActive(false); 
        Time.timeScale = 1f;             
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void StartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("GameScene");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan Çıkıldı!");
        Application.Quit();
    }
}