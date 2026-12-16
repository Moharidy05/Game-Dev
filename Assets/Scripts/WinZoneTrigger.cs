using UnityEngine;

public class WinZoneTrigger : MonoBehaviour
{
    public UIManager uiManager;
    private bool hasWon = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasWon) return;

        if (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null)
        {
            hasWon = true;

            if (uiManager == null)
            {
                uiManager = FindFirstObjectByType<UIManager>();
            }

            if (uiManager != null)
            {
                uiManager.ShowWinScreen();
            }
        }
    }
}