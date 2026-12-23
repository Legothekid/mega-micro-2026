using UnityEngine;

namespace MandM
{
    [CreateAssetMenu(fileName = "RandomLineItem", menuName = "MandM/RandomLineItem")]
    public class RandomLineItem : ScriptableObject
    {
        [SerializeField] private LineItem[] lineItems;
        
        // Resolve this line item only once
        public LineItem Resolved
        {
            get
            {
                return Resolve();
            }
        }

        private LineItem Resolve()
        {

            int sumOfWeights = 0;
            foreach (LineItem li in lineItems)
            {
                sumOfWeights += li.weight;
            }

            int index = Random.Range(1, sumOfWeights + 1);
            foreach (LineItem li in lineItems)
            {
                index -= li.weight;
                if (index <= 0)
                {
                    return li;
                }
            }
            return null;
        }
    }
}