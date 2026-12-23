using UnityEngine;

namespace MandM
{
    public class BobaAudio : MonoBehaviour
    {
        public static BobaAudio Instance;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip moveClip;
        [SerializeField] private AudioClip selectClip;
        [SerializeField] private AudioClip bgClip;
        [Range(0f, 1f)] [SerializeField] private float bgVolume = 0.5f;

        [HideInInspector] public AudioSource move;
        [HideInInspector] public AudioSource select;
        [HideInInspector] public AudioSource bg;

        public void Start()
        {
            if (Instance == null)
            {
                Instance = this;
                move = Managers.AudioManager.CreateAudioSource();
                select = Managers.AudioManager.CreateAudioSource();
                bg = Managers.AudioManager.CreateAudioSource();

                move.clip = moveClip;
                select.clip = selectClip;
                bg.clip = bgClip;

                bg.volume = bgVolume;
                bg.Play();
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}