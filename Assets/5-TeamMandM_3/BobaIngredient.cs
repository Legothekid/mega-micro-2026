using UnityEngine;
using UnityEngine.Events;

namespace MandM
{
    public class BobaIngredient : Vertex
    {
        public string itemName;
        private bool selected = false;

        public UnityEvent Selected;

        public override void OnSelect()
        {
            if (!selected)
            {
                selected = true;
                BobaManager.Instance.AddItemToProduct(itemName);
                Selected?.Invoke();
            }
        }
    }
}