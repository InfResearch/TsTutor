using System.Collections.Generic;

public class Grid
{
    public static int radius;
    public static float cellSize;
    public readonly List<Vertex_Hex> hexes = new List<Vertex_Hex>();
    public readonly List<Vertex_Mid> mids = new List<Vertex_Mid>();
    public readonly List<Vertex_Center> centers = new List<Vertex_Center>();
    public readonly List<Vertex> Vertices = new List<Vertex>();
    public readonly List<Edge> edges = new List<Edge>();
    public readonly List<Triangle> triangles = new List<Triangle>();
    public readonly List<Quad> quads = new List<Quad>();
    public readonly List<SubQuad> subQuads = new List<SubQuad>();

    public Grid(int radius, float cellSize, int relaxTimes)
    {
        Grid.radius = radius;
        Grid.cellSize = cellSize;
        Vertex_Hex.Hex(hexes, radius);
        Triangle.Triangle_Hex(hexes, mids, centers, edges, triangles);
        while (Triangle.HasNeighborTriangles(triangles))
        {
            Triangle.RandomlyMergeTriangles(mids, centers, edges, triangles, quads);
        }

        Vertices.AddRange(hexes);
        Vertices.AddRange(mids);
        Vertices.AddRange(centers);

        foreach (var triangle in triangles)
        {
            triangle.Subdivide(subQuads);
        }

        foreach (var quad in quads)
        {
            quad.Subdivide(subQuads);
        }

        for (int i = 0; i < relaxTimes; i++)
        {
            foreach (var subQuad in subQuads)
            {
                subQuad.CalculateRelaxOffset();
            }

            foreach (var vertex in Vertices)
            {
                vertex.Relax();
            }
        }
    }
}