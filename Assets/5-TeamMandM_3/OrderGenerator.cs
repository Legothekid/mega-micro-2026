using System.Collections.Generic;
using UnityEngine;

namespace MandM
{
    // The Order Generator will read in a list of items and the probability that someone orders them.
    // It will randomly determine an order by rolling each line. 
    // A line item contains a smaller list of individual items that shouldn't appear together.
    //      In particular, there should only be one choice of tea per order.
    public class OrderGenerator : MonoBehaviour
    {
        [SerializeField] private RandomLineItem[] possibilitySpace;
        [SerializeField] private float[] localYPositions;

        private List<LineItem> finalOrder = new List<LineItem>();
        private List<string> orderStrings = new List<string>();

        private void Awake()
        {
            finalOrder.Clear();

            foreach (RandomLineItem rli in possibilitySpace)
            {
                LineItem resolved = rli.Resolved;
                if (resolved.logoPrefab != null)
                {
                    finalOrder.Add(resolved);
                    if (!string.IsNullOrEmpty(resolved.itemName))
                        orderStrings.Add(resolved.itemName);
                }
            }


        }

        private void Start()
        {
            for (int i = 0; i < finalOrder.Count; i++)
            {
                GameObject logo = Instantiate(finalOrder[i].logoPrefab, transform);
                logo.GetComponent<RectTransform>().anchoredPosition = 
                    new Vector2(0, localYPositions[i]);
                
            }
        }

        public bool OrderFilled(List<string> items)
        {
            if (items.Count != orderStrings.Count) return false;

            // Compare order
            for (int i = 0; i < items.Count; i++)
            {
                if (!items[i].Equals(orderStrings[i])) return false;
            }
            return true;
        }
    }
}
