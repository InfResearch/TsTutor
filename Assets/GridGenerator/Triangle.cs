using System;
using System.Collections.Generic;
using System.Linq;

public class Triangle
{
    public readonly Vertex_Hex a;
    public readonly Vertex_Hex b;
    public readonly Vertex_Hex c;
    public readonly Vertex_Hex[] vertices;

    public readonly Edge ab;
    public readonly Edge bc;
    public readonly Edge ac;
    public readonly Edge[] edges;
    public readonly Vertex_TriangleCenter center;

    public Triangle(Vertex_Hex a, Vertex_Hex b, Vertex_Hex c, List<Vertex_Mid> mids, List<Vertex_Center> centers, List<Edge> edges, List<Triangle> triangles)
    {
        this.a = a;
        this.b = b;
        this.c = c;
        vertices = new Vertex_Hex[] { a, b, c };

        ab = Edge.FindEdge(a, b, edges);
        bc = Edge.FindEdge(b, c, edges);
        ac = Edge.FindEdge(a, c, edges);
        if (ab == null)
        {
            ab = new Edge(a, b, edges, mids);
        }

        if (bc == null)
        {
            bc = new Edge(b, c, edges, mids);
        }

        if (ac == null)
        {
            ac = new Edge(a, c, edges, mids);
        }

        this.edges = new[] { ab, bc, ac };

        center = new Vertex_TriangleCenter(this);
        triangles.Add(this);
        centers.Add(center);
    }

    public static void Triangle_Ring(int radius, List<Vertex_Hex> hexes, List<Vertex_Mid> mids, List<Vertex_Center> centers, List<Edge> edges, List<Triangle> triangles)
    {
        List<Vertex_Hex> inner = Vertex_Hex.GrabRing(radius - 1, hexes);
        List<Vertex_Hex> outer = Vertex_Hex.GrabRing(radius, hexes);
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < radius; j++)
            {
                // 创建两个顶点在外圈，一个顶点在内圈的三角形
                Vertex_Hex a = outer[i * radius + j];
                Vertex_Hex b = outer[(i * radius + j + 1) % outer.Count];
                Vertex_Hex c = inner[(i * (radius - 1) + j) % inner.Count];
                new Triangle(a, b, c, mids, centers, edges, triangles);
                // 创建一个顶点在外圈，两个顶点在内圈的三角形
                if (j > 0)
                {
                    Vertex_Hex d = inner[i * (radius - 1) + j - 1];
                    new Triangle(a, c, d, mids, centers, edges, triangles);
                }
            }
        }
    }

    public static void Triangle_Hex(List<Vertex_Hex> hexes, List<Vertex_Mid> mids, List<Vertex_Center> centers, List<Edge> edges, List<Triangle> triangles)
    {
        for (int i = 1; i <= Grid.radius; i++)
        {
            Triangle_Ring(i, hexes, mids, centers, edges, triangles);
        }
    }

    public bool IsNeighbor(Triangle target)
    {
        HashSet<Edge> intersection = new HashSet<Edge>(edges);
        intersection.IntersectWith(target.edges);
        return intersection.Count == 1;
    }

    public List<Triangle> FindAllNeighborTriangles(List<Triangle> triangles)
    {
        List<Triangle> result = new List<Triangle>();
        foreach (var triangle in triangles)
        {
            if (IsNeighbor(triangle))
            {
                result.Add(triangle);
            }
        }

        return result;
    }

    public Edge NeighborEdge(Triangle neighbor)
    {
        HashSet<Edge> intersection = new HashSet<Edge>(edges);
        intersection.IntersectWith(neighbor.edges);
        return intersection.Single();
    }

    public Vertex_Hex IsolateVertex_Self(Triangle neighbor)
    {
        HashSet<Vertex_Hex> exception = new HashSet<Vertex_Hex>(vertices);
        exception.ExceptWith(NeighborEdge(neighbor).hexes);
        return exception.Single();
    }

    public Vertex_Hex IsolateVertex_Neighbor(Triangle neighbor)
    {
        HashSet<Vertex_Hex> exception = new HashSet<Vertex_Hex>(neighbor.vertices);
        exception.ExceptWith(NeighborEdge(neighbor).hexes);
        return exception.Single();
    }

    public void MergeNeighborTriangles(Triangle neighbor, List<Vertex_Mid> mids, List<Vertex_Center> centers, List<Edge> edges, List<Triangle> triangles, List<Quad> quads)
    {
        Vertex_Hex a = IsolateVertex_Self(neighbor);
        Vertex_Hex b = vertices[(Array.IndexOf(vertices, a) + 1) % 3];
        Vertex_Hex c = IsolateVertex_Neighbor(neighbor);
        Vertex_Hex d = neighbor.vertices[(Array.IndexOf(neighbor.vertices, c) + 1) % 3];
        Quad quad = new Quad(a, b, c, d, centers, edges, quads);
        edges.Remove(NeighborEdge(neighbor));
        mids.Remove(NeighborEdge(neighbor).mid);
        centers.Remove(this.center);
        centers.Remove(neighbor.center);
        triangles.Remove(this);
        triangles.Remove(neighbor);
    }

    public static bool HasNeighborTriangles(List<Triangle> triangles)
    {
        foreach (var a in triangles)
        {
            foreach (var b in triangles)
            {
                if (a.IsNeighbor(b))
                    return true;
            }
        }

        return false;
    }

    public static void RandomlyMergeTriangles(List<Vertex_Mid> mids, List<Vertex_Center> centers, List<Edge> edges, List<Triangle> triangles, List<Quad> quads)
    {
        int randomIndex = UnityEngine.Random.Range(0, triangles.Count);
        List<Triangle> neighbors = triangles[randomIndex].FindAllNeighborTriangles(triangles);
        if (neighbors.Count != 0)
        {
            int randomNeighborIndex = UnityEngine.Random.Range(0, neighbors.Count);
            triangles[randomIndex].MergeNeighborTriangles(neighbors[randomNeighborIndex], mids, centers, edges, triangles, quads);
        }
    }

    public void Subdivide(List<SubQuad> subquads)
    {
        SubQuad quad_a = new SubQuad(a, ab.mid, center, ac.mid, subquads);
        SubQuad quad_b = new SubQuad(b, bc.mid, center, ab.mid, subquads);
        SubQuad quad_c = new SubQuad(c, ac.mid, center, bc.mid, subquads);
        a.subQuads.Add(quad_a);
        b.subQuads.Add(quad_b);
        c.subQuads.Add(quad_c);

        center.subQuads.Add(quad_a);
        center.subQuads.Add(quad_b);
        center.subQuads.Add(quad_c);
        ab.mid.subQuads.Add(quad_a);
        ab.mid.subQuads.Add(quad_b);
        bc.mid.subQuads.Add(quad_b);
        bc.mid.subQuads.Add(quad_c);
        ac.mid.subQuads.Add(quad_c);
        ac.mid.subQuads.Add(quad_a);

        quad_a.neighbors[1] = quad_b;
        quad_a.neighborVertices.Add(quad_b, new Vertex[] { ab.mid, center });
        quad_a.neighbors[2] = quad_c;
        quad_a.neighborVertices.Add(quad_c, new Vertex[] { ac.mid, center });
        quad_b.neighbors[1] = quad_c;
        quad_b.neighborVertices.Add(quad_c, new Vertex[] { bc.mid, center });
        quad_b.neighbors[2] = quad_a;
        quad_b.neighborVertices.Add(quad_a, new Vertex[] { ab.mid, center });
        quad_c.neighbors[1] = quad_a;
        quad_c.neighborVertices.Add(quad_a, new Vertex[] { ac.mid, center });
        quad_c.neighbors[2] = quad_b;
        quad_c.neighborVertices.Add(quad_b, new Vertex[] { bc.mid, center });
    }
}