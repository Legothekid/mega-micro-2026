using UnityEngine;
using UnityEngine.UI;

namespace MandM
{
    public class ChangeTea : MonoBehaviour
    {
        [SerializeField] private Image tea;
        [SerializeField] private Sprite sprite;

        public void Change()
        {
            tea.sprite = sprite;
        }
    }
}