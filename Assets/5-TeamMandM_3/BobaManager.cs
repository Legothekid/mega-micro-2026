using System.Collections.Generic;
using UnityEngine;
namespace MandM
{
    public class BobaManager : MonoBehaviour
    {
        public static BobaManager Instance;

        private static readonly KeyCode[] directions = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };
        private static readonly KeyCode select = KeyCode.Space;

        [SerializeField] private Vertex[] vertices;
        [SerializeField] private Edge[] edges;
        [SerializeField] private RectTransform border;

        private readonly Map map = new Map();
        private Vertex currentVertex;

        // Order matters
        public readonly List<string> productItems = new List<string>();

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
        }

        private void Start()
        {
            // Build the map
            currentVertex = vertices[0];
            AdjustBorderPosition();
            foreach (Vertex vertex in vertices) map.AddVertex(vertex);
            foreach (Edge edge in edges) map.AddEdge(edge);
        }

        private void Update()
        {
            foreach (KeyCode direction in directions)
            {
                if (Input.GetKeyDown(direction))
                {
                    currentVertex = map.Move(currentVertex, direction);
                    BobaAudio.Instance.move.Play();
                    AdjustBorderPosition();
                    break;
                }
            }

            if (Input.GetKeyDown(select))
            {
                currentVertex.OnSelect();
                BobaAudio.Instance.select.Play();
            }
        }

        private void AdjustBorderPosition()
        {
            border.anchoredPosition = currentVertex.selectorCell.anchoredPosition;
            border.offsetMax = currentVertex.selectorCell.offsetMax;
            border.offsetMin = currentVertex.selectorCell.offsetMin;
        }

        public void AddItemToProduct(string item)
        {
            productItems.Add(item);
        }

        public void RemoveItemFromProduct(string item)
        {
            productItems.Remove(item);
        }
    }
}
