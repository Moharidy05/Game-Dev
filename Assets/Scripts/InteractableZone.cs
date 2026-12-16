using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class InteractableZone : MonoBehaviour
{
    [Header("Interaction Settings")]
    public string promptMessage = "Press [E] to Activate";
    public float requiredEnergyCost = 15f;
    public bool oneTimeUse = true;

    [Header("Events (Hook up Doors, Animations, Audio in Inspector)")]
    public UnityEvent onPlayerEnterZone;
    public UnityEvent onPlayerExitZone;
    public UnityEvent onInteracted;

    private bool isUsed = false;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    public void SetPlayerInRange(bool inRange)
    {
        if (inRange && isUsed && oneTimeUse) return;

        if (inRange)
        {
            onPlayerEnterZone?.Invoke();
        }
        else
        {
            onPlayerExitZone?.Invoke();
        }
    }

    public void TriggerInteraction(GameObject interactor)
    {
        if (isUsed && oneTimeUse) return;

        if (oneTimeUse)
        {
            isUsed = true;
            onPlayerExitZone?.Invoke();
        }

        onInteracted?.Invoke();
    }
}