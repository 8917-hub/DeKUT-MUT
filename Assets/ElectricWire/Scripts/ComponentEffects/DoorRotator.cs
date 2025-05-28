using UnityEngine;

namespace ElectricWire
{
    public class DoorRotator : MonoBehaviour
    {
        [Header("Sound")]
        public AudioSource audioSource;
        public AudioClip openSound;
        public AudioClip closeSound;

        public void TurnOnOff(bool isOn)
        {
            if (isOn)
            {
                transform.localRotation = new Quaternion(0f, -0.7071068f, 0f, 0.7071068f);
                if (openSound != null && audioSource != null)
                    audioSource.PlayOneShot(openSound);
            }
            else
            {
                transform.localRotation = Quaternion.identity;
                if (closeSound != null && audioSource != null)
                    audioSource.PlayOneShot(closeSound);
            }
        }
    }
}
