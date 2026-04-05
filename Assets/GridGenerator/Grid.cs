using System.Collections.Generic;

public class Grid
{
    public static int radius;
    public static int height;
    public static float cellSize;
    public static float cellHeight;
    public readonly List<Vertex_Hex> hexes = new List<Vertex_Hex>();
    public readonly List<Vertex_Mid> mids = new List<Vertex_Mid>();
    public readonly List<Vertex_Center> centers = new List<Vertex_Center>();
    public readonly List<Vertex> vertices = new List<Vertex>();
    public readonly List<Edge> edges = new List<Edge>();
    public readonly List<Triangle> triangles = new List<Triangle>();
    public readonly List<Quad> quads = new List<Quad>();
    public readonly List<SubQuad> subQuads = new List<SubQuad>();
    public readonly List<SubQuad_Cube> subQuad_Cubes = new List<SubQuad_Cube>();

    public Grid(int radius, int height, float cellSize, float cellHeight, int relaxTimes)
    {
        Grid.radius = radius;
        Grid.height = height;
        Grid.cellSize = cellSize;
        Grid.cellHeight = cellHeight;
        Vertex_Hex.Hex(hexes, radius);
        Triangle.Triangle_Hex(hexes, mids, centers, edges, triangles);
        while (Triangle.HasNeighborTriangles(triangles))
        {
            Triangle.RandomlyMergeTriangles(mids, centers, edges, triangles, quads);
        }

        vertices.AddRange(hexes);
        vertices.AddRange(mids);
        vertices.AddRange(centers);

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

            foreach (var vertex in vertices)
            {
                vertex.Relax();
            }
        }

        foreach (var vertex in vertices)
        {
            vertex.index = vertices.IndexOf(vertex);
            vertex.BoundaryCheck();
            if (vertex is Vertex_Hex vertex_Hex)
            {
                vertex_Hex.NeighborSubQuadCheck();
            }
            for (int i = 0; i < Grid.height + 1; i++)
            {
                vertex.vertex_Ys.Add(new Vertex_Y(vertex, i));
            }
        }

        foreach (var subQuad in subQuads)
        {
            for (int i = 0; i < Grid.height; i++)
            {
                subQuad.subQuad_Cubes.Add(new SubQuad_Cube(subQuad, i, subQuad_Cubes));
            }
        }
        foreach (var subQuad in subQuads)
        {
            foreach (SubQuad_Cube subQuad_Cube in subQuad.subQuad_Cubes)
            {
                subQuad_Cube.NeighborsCheck();
            }
        }
    }
}