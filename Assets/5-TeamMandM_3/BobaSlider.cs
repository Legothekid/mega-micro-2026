using UnityEngine;
using UnityEngine.Events;

namespace MandM
{
    public class BobaSlider : Vertex
    {
        [SerializeField] private SliderStage[] stages;
        [SerializeField] private RectTransform bar;

        [HideInInspector] public int index = 0;
        public UnityEvent SliderIncreased;

        public void Start()
        {
            if (!string.IsNullOrEmpty(stages[index].stageName))
                BobaManager.Instance.AddItemToProduct(stages[index].stageName);
            bar.anchoredPosition = new Vector2(stages[index].xPos, bar.anchoredPosition.y);
        }

        public override void OnSelect()
        {
            index = index + 1;
            if (index < stages.Length)
            {
                SliderIncreased?.Invoke();
                bar.anchoredPosition = new Vector2(stages[index].xPos, bar.anchoredPosition.y);

                if (!string.IsNullOrEmpty(stages[index - 1].stageName))
                    BobaManager.Instance.RemoveItemFromProduct(stages[index - 1].stageName);
                BobaManager.Instance.AddItemToProduct(stages[index].stageName);
            } else
            {
                // No return.
                index = stages.Length - 1;
            }
        }
    }

    [System.Serializable]
    class SliderStage
    {
        public string stageName;
        public int xPos;
    }
}