using System.Collections.Generic;

public class Edge
{
    public readonly HashSet<Vertex_Hex> hexes;

    public readonly Vertex_Mid mid;
    public Edge(Vertex_Hex a, Vertex_Hex b, List<Edge> edges, List<Vertex_Mid> mids)
    {
        hexes = new HashSet<Vertex_Hex> { a, b };
        edges.Add(this);
        mid = new Vertex_Mid(this, mids);
    }

    public static Edge FindEdge(Vertex_Hex a, Vertex_Hex b, List<Edge> edges)
    {
        foreach (var edge in edges)
        {
            if (edge.hexes.Contains(a) && edge.hexes.Contains(b))
            {
                return edge;
            }
        }

        return null;
    }
}