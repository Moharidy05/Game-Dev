using System;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerCollisionHandler : MonoBehaviour
{
    [Header("Respawn Checkpoint")]
    public Transform currentCheckpoint;

    //for hendy 34an 3l ai and for badr 34an el game logic
    public bool IsInShadowZone { get; private set; }
    public event Action<float> OnEnergyCrystalCollected;
    public event Action OnPlayerCaughtByEnemy;
    public event Action OnPlayerFellInHazard;
    public event Action OnLevelGoalReached;

    private PlayerController playerController;
    private InteractableZone activeInteractable;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        playerController.OnInteractPressed += HandleInteract;
    }

    private void OnDisable()
    {
        playerController.OnInteractPressed -= HandleInteract;
    }

    private void HandleInteract()
    {
        if (activeInteractable != null)
        {
            activeInteractable.TriggerInteraction(gameObject);
        }
    }

    //collision detection for moving platforms and hazards
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("MovingPlatform") && hit.normal.y > 0.5f)
        {
            playerController.SetMovingPlatform(hit.transform);
        }
        else if (hit.normal.y > 0.5f)
        {
            playerController.SetMovingPlatform(null);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ShadowZone"))
        {
            IsInShadowZone = true;
        }
        else if (other.CompareTag("EnergyCrystal"))
        {
            OnEnergyCrystalCollected?.Invoke(20f);
            other.gameObject.SetActive(false);
        }
        else if (other.CompareTag("Hazard"))
        {
            OnPlayerFellInHazard?.Invoke();
            RespawnAtCheckpoint();
        }
        else if (other.CompareTag("Enemy"))
        {
            OnPlayerCaughtByEnemy?.Invoke();
        }
        else if (other.CompareTag("Checkpoint"))
        {
            currentCheckpoint = other.transform;
        }
        else if (other.CompareTag("Finish"))
        {
            OnLevelGoalReached?.Invoke();
        }

        if (other.TryGetComponent(out InteractableZone zone))
        {
            activeInteractable = zone;
            zone.SetPlayerInRange(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ShadowZone"))
        {
            IsInShadowZone = false;
        }

        if (other.TryGetComponent(out InteractableZone zone) && activeInteractable == zone)
        {
            zone.SetPlayerInRange(false);
            activeInteractable = null;
        }
    }

    public void RespawnAtCheckpoint()
    {
        if (currentCheckpoint != null)
        {
            playerController.TeleportTo(currentCheckpoint.position);
        }
    }
}