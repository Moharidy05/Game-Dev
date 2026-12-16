using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject hudPanel;
    public GameObject pauseMenuPanel;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("HUD Elements")]
    public Slider energySlider;
    public TMP_Text energyText;
    public GameObject interactPrompt;
    public TMP_Text interactPromptText;

    [Header("End Screen Elements")]
    public TMP_Text remainingEnergyText;

    [Header("Testing (Uncheck before final build)")]
    public bool enableTestKeys = true;

    private float currentEnergy = 100f;
    private bool isPaused = false;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
        hudPanel.SetActive(true);
        pauseMenuPanel.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        interactPrompt.SetActive(false);

        UpdateEnergy(100f);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        if (enableTestKeys && !isPaused && !isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.K)) UpdateEnergy(currentEnergy - 15f);
            if (Input.GetKeyDown(KeyCode.H)) UpdateEnergy(currentEnergy + 20f);
            if (Input.GetKeyDown(KeyCode.T))
            {
                if (interactPrompt.activeSelf) HideInteractPrompt();
                else ShowInteractPrompt("[E] Unlock Gate (15 Energy)");
            }
            if (Input.GetKeyDown(KeyCode.V)) ShowWinScreen();
            if (Input.GetKeyDown(KeyCode.L)) ShowLoseScreen();
        }
    }

    public void UpdateEnergy(float newEnergy)
    {
        currentEnergy = Mathf.Clamp(newEnergy, 0f, 100f);
        energySlider.value = currentEnergy;
        energyText.text = "LANTERN ENERGY: " + Mathf.RoundToInt(currentEnergy) + "%";

        if (currentEnergy <= 0f && !isGameOver)
        {
            ShowLoseScreen();
        }
    }

    public void ShowInteractPrompt(string message)
    {
        interactPromptText.text = message;
        interactPrompt.SetActive(true);
    }

    public void HideInteractPrompt()
    {
        interactPrompt.SetActive(false);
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

    public void ShowWinScreen()
    {
        isGameOver = true;
        hudPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        winPanel.SetActive(true);
        remainingEnergyText.text = "Remaining Energy: " + Mathf.RoundToInt(currentEnergy) + "%";

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShowLoseScreen()
    {
        isGameOver = true;
        hudPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        losePanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}