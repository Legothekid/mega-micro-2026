using UnityEngine;

namespace MandM
{
    [CreateAssetMenu(fileName = "LineItem", menuName = "MandM/LineItem")]
    public class LineItem : ScriptableObject
    {
        public GameObject logoPrefab;
        public string itemName;
        public int weight;
    }
}