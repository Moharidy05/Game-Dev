using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerFootsteps : MonoBehaviour
{
    public AudioClip[] footstepSounds;
    public float pitchVariation = 0.08f;

    private AudioSource audioSource;
    private CharacterController controller;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        controller = GetComponentInParent<CharacterController>();
    }

    // Called by Animation Events on the Running and Crouched Walking clips,
    // on the frames where a foot lands. The event's float is the step volume,
    // so sneaking steps are quieter than running ones.
    public void Footstep(float volume)
    {
        if (footstepSounds == null || footstepSounds.Length == 0) return;
        if (controller != null && !controller.isGrounded) return;

        AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
        audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        audioSource.PlayOneShot(clip, volume);
    }
}
