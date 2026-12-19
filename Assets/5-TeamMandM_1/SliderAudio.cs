using UnityEngine;

namespace MandM
{
    public class SliderAudio : MonoBehaviour
    {
        public static SliderAudio Instance;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip toppingCollisionClip;
        [SerializeField] private AudioClip alarmClip;
        [SerializeField] private AudioClip bgClip;

        [HideInInspector] public AudioSource toppingCollision;
        [HideInInspector] public AudioSource alarm;
        [HideInInspector] public AudioSource bg;

        public void Start()
        {
            if (Instance == null)
            {
                Instance = this;
                toppingCollision = Managers.AudioManager.CreateAudioSource();
                alarm = Managers.AudioManager.CreateAudioSource();
                bg = Managers.AudioManager.CreateAudioSource();

                toppingCollision.clip = toppingCollisionClip;
                alarm.clip = alarmClip;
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