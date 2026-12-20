using System.Linq;
using UnityEngine;

namespace MandM
{
    public class LumpReduction : MonoBehaviour
    {
        public SpriteRenderer lumps;
        public Sprite[] stages;
        public Whisk whisk;

        private void OnEnable()
        {
            whisk.correctInput.AddListener(UpdateLumps);
        }

        private void OnDisable()
        {
            whisk.correctInput.RemoveListener(UpdateLumps);
        }

        private void UpdateLumps()
        {
            lumps.sprite = stages[Mathf.RoundToInt((stages.Length - 1) * whisk.GetProgress())];
        }
    }
}