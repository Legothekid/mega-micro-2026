using UnityEngine;

namespace MandM
{
    public class ParticlesOnStun : MonoBehaviour
    {
        [SerializeField] private ParticleSystem m_ParticleSystem;
        [SerializeField] private Whisk whisk;

        private void OnEnable()
        {
            whisk.stunnedFor.AddListener(PlayParticles);
        }

        private void OnDisable()
        {
            whisk.stunnedFor.RemoveListener(PlayParticles);
        }

        private void PlayParticles(float intensity)
        {
            m_ParticleSystem.Emit((int)(20 * intensity));
            //m_ParticleSystem.Play();
        }
    }
}