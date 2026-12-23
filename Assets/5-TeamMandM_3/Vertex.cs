using UnityEngine;

namespace MandM
{
    public abstract class Vertex : MonoBehaviour
    {
        [Tooltip("Used to resize the selector UI")]
        public RectTransform selectorCell;
        public abstract void OnSelect();
    }
}
