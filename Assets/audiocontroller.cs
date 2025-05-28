using UnityEngine;

public class PuzzleCompleteAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip doorOpenClip;
    public AudioClip winSoundClip;

    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Optional Door Object")]
    public Animator doorAnimator;

    private bool puzzleSolved = false;

    public void OnPuzzleSolved()
    {
        if (puzzleSolved) return;
        puzzleSolved = true;

        // Play door opening sound
        if (doorOpenClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(doorOpenClip);
        }

        // Optional: Trigger door animation
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger("Open");
        }

        // Play win sound after a delay (e.g., 1.5 seconds)
        if (winSoundClip != null && audioSource != null)
        {
            Invoke(nameof(PlayWinSound), 1.5f);
        }
    }

    private void PlayWinSound()
    {
        audioSource.PlayOneShot(winSoundClip);
    }
}
