using System.Collections.Generic;
using UnityEngine;

namespace MandM
{
    public class Map
    {
        private Dictionary<Vertex, HashSet<Edge>> adjacency = new Dictionary<Vertex, HashSet<Edge>>();

        public void AddVertex(Vertex toAdd)
        {
            adjacency.Add(toAdd, new HashSet<Edge>());
        }

        public void AddEdge(Edge toAdd)
        {
            adjacency[toAdd.FromVertex].Add(toAdd);
        }

        public Vertex Move(Vertex current, KeyCode inputDirection)
        {
            HashSet<Edge> edges = adjacency[current];
            foreach (Edge edge in edges)
            {
                // Check if any edge goes in that direction
                if (edge.Key == inputDirection)
                {
                    return edge.ToVertex;
                }
            }

            // Default to this vertex if the selected direction does not go anywhere
            return current;
        }

        public override string ToString()
        {
            string message = "Map\n";
            foreach (Vertex vertex in adjacency.Keys)
            {
                string line = vertex.gameObject.name;
                line += " connected to ";
                foreach (Edge edge in adjacency[vertex])
                {
                    line += edge.ToVertex.gameObject.name + " (" + edge.Key + "), "; 
                }
                line = line.Trim(' ').Trim(',') + "\n";
                message += line;
            }
            return message;
        }
    }
}
