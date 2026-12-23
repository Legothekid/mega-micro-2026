using UnityEngine;

namespace MandM
{
    [System.Serializable]
    public class Edge
    {
        [SerializeField] private Vertex fromVertex;
        [SerializeField] private Vertex toVertex;
        [SerializeField] private WASD direction;

        public Vertex FromVertex { get { return fromVertex; } }
        public Vertex ToVertex { get { return toVertex; } }
        public KeyCode Key
        {
            get
            {
                switch (direction)
                {
                    case WASD.W: return KeyCode.W;
                    case WASD.A: return KeyCode.A;
                    case WASD.S: return KeyCode.S;
                    case WASD.D: return KeyCode.D;
                    default: throw new System.Exception("How did we get here? Direction: " + direction);
                }
            }
        }
    }

    public enum WASD
    {
        W,
        A,
        S,
        D
    }
}