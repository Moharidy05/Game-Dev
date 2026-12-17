using UnityEngine;

public class KillZoneTrigger : MonoBehaviour
{
    public UIManager uiManager;
    private bool isDead = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Player") || other.GetComponent<CharacterController>() != null)
        {
            isDead = true;

            if (uiManager == null)
            {
                uiManager = FindFirstObjectByType<UIManager>();
            }

            if (uiManager != null)
            {
                uiManager.ShowLoseScreen();
            }
        }
    }
}