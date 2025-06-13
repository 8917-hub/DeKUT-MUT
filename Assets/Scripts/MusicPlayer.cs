using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip backgroundMusic;
    private AudioSource audioSource;

    void Start()
    {
        // Create and configure the AudioSource
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 1f;

        // Check for issues
        if (backgroundMusic == null)
        {
            Debug.LogWarning("No AudioClip assigned!");
            return;
        }

        Debug.Log("Playing background music: " + backgroundMusic.name);
        audioSource.Play();

        Debug.Log("AudioSource settings: " +
          "\n - Mute: " + audioSource.mute +
          "\n - Volume: " + audioSource.volume +
          "\n - Loop: " + audioSource.loop +
          "\n - Output: " + (audioSource.outputAudioMixerGroup != null ? audioSource.outputAudioMixerGroup.name : "None"));
    
    }
}
