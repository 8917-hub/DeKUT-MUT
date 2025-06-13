using UnityEngine;

public class RoomAudioAnnouncer : MonoBehaviour
{
    [SerializeField] private AudioClip roomClip;
    [SerializeField] private AudioSource audioSource;

    private void Start()
    {
        if (roomClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(roomClip);
        }
    }
}
