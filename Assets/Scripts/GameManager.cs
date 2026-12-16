using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public PlayerController playerController;
    public PlayerCollisionHandler collisionHandler;
    public UIManager uiManager;

    [Header("Energy Settings")]
    public float maxEnergy = 100f;
    public float currentEnergy = 100f;
    public float jumpCost = 5f;
    public float flareCost = 20f;

    private void Start()
    {
        currentEnergy = maxEnergy;
        if (uiManager != null)
            uiManager.UpdateEnergy(currentEnergy);
    }

    private void OnEnable()
    {
        if (playerController != null)
        {
            playerController.OnJumpExecuted += HandleJump;
            playerController.OnFlarePressed += HandleFlare;
        }

        if (collisionHandler != null)
        {
            collisionHandler.OnEnergyCrystalCollected += AddEnergy;
            collisionHandler.OnPlayerCaughtByEnemy += HandleLose;
            collisionHandler.OnLevelGoalReached += HandleWin;
        }
    }

    private void OnDisable()
    {
        if (playerController != null)
        {
            playerController.OnJumpExecuted -= HandleJump;
            playerController.OnFlarePressed -= HandleFlare;
        }

        if (collisionHandler != null)
        {
            collisionHandler.OnEnergyCrystalCollected -= AddEnergy;
            collisionHandler.OnPlayerCaughtByEnemy -= HandleLose;
            collisionHandler.OnLevelGoalReached -= HandleWin;
        }
    }

    private void HandleJump()
    {
        SpendEnergy(jumpCost);
    }

    private void HandleFlare()
    {
        SpendEnergy(flareCost);
    }

    public void SpendEnergy(float amount)
    {
        currentEnergy = Mathf.Clamp(currentEnergy - amount, 0f, maxEnergy);
        if (uiManager != null)
            uiManager.UpdateEnergy(currentEnergy);
    }

    public void AddEnergy(float amount)
    {
        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0f, maxEnergy);
        if (uiManager != null)
            uiManager.UpdateEnergy(currentEnergy);
    }

    private void HandleLose()
    {
        if (uiManager != null)
            uiManager.ShowLoseScreen();
    }

    private void HandleWin()
    {
        if (uiManager != null)
            uiManager.ShowWinScreen();
    }
}