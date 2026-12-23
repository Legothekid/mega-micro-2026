using UnityEngine;

namespace MandM
{
    public class Dropper : MonoBehaviour
    {
        [SerializeField] private GameObject[] items;
        [SerializeField] private int dropAmount = 20;
        private int index = 0;

        public void Drop()
        {
            for (int i = 0; i < dropAmount; i++)
            {
                RectTransform di = DropItem().GetComponent<RectTransform>();
                di.anchoredPosition = GetRandomPositionWithinRect();
                di.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
            }
        }

        private Vector2 GetRandomPositionWithinRect()
        {
            RectTransform rt = GetComponent<RectTransform>();
            float x = Random.Range(rt.offsetMin.x, rt.offsetMax.x);
            float y = Random.Range(rt.offsetMin.y, rt.offsetMax.y);
            return new Vector2(x, y);
        }

        private GameObject DropItem()
        {
            GameObject dropped = Instantiate(items[index], transform);
            index = (index + 1) % items.Length;

            return dropped;
        }
    }
}