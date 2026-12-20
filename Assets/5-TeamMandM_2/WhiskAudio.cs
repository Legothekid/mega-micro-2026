using UnityEngine;

namespace MandM
{
    public class WhiskAudio : MonoBehaviour
    {
        public static WhiskAudio Instance;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip whiskSoundClip;
        [SerializeField] private AudioClip bgClip;

        [HideInInspector] public AudioSource whiskSound;
        [HideInInspector] public AudioSource bg;

        public void Start()
        {
            if (Instance == null)
            {
                Instance = this;
                whiskSound = Managers.AudioManager.CreateAudioSource();
                bg = Managers.AudioManager.CreateAudioSource();

                whiskSound.clip = whiskSoundClip;
                bg.clip = bgClip;

                bg.Play();
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}