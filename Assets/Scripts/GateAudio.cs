using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GateAudio : MonoBehaviour
{
    public AudioClip openSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Called by the Animation Event at the start of the gate's Open clip.
    public void PlayOpenSound()
    {
        if (openSound != null)
        {
            audioSource.PlayOneShot(openSound);
        }
    }
}
