using UnityEngine;

namespace MandM
{
    public class ReduceSizeWithMistakes : MonoBehaviour
    {
        [SerializeField] private Whisk whisk;
        [SerializeField] private Transform toReduce;
        [SerializeField] private float floor = 0.5f;

        private float lastMistakeRatio = 1f;

        private void Update()
        {
            if (whisk.MistakeRatio != lastMistakeRatio)
            {
                lastMistakeRatio = whisk.MistakeRatio;
                toReduce.localScale = ((1f - floor) * whisk.MistakeRatio + floor) * Vector3.one;
                if (whisk.MistakeRatio <= 0) toReduce.gameObject.SetActive(false);
            }
        }
    }
}