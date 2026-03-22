using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Vertex
{
    public Vector3 initialPosition;
    public Vector3 currentPosition;
    public Vector3 offset = Vector3.zero;

    public void Relax()
    {
        currentPosition = initialPosition + offset;
    }
}

public class Coord
{
    public readonly int q;
    public readonly int r;
    public readonly int s;
    public readonly Vector3 worldPosition;

    public Coord(int q, int r, int s)
    {
        this.q = q;
        this.r = r;
        this.s = s;
        worldPosition = WorldPosition();
    }

    public Vector3 WorldPosition()
    {
        return new Vector3(q * Mathf.Sqrt(3) / 2, 0, -(float)r - ((float)q / 2)) * 2 * Grid.cellSize;
    }

    static public Coord[] directions = new[]
    {
        new Coord(0, 1, -1),
        new Coord(-1, 1, 0),
        new Coord(-1, 0, 1),
        new Coord(0, -1, 1),
        new Coord(1, -1, 0),
        new Coord(1, 0, -1),
    };

    public static Coord Direction(int direction)
    {
        return directions[direction];
    }

    public Coord Add(Coord coord)
    {
        return new Coord(q + coord.q, r + coord.r, s + coord.s);
    }

    public Coord Scale(int k)
    {
        return new Coord(q * k, r * k, s * k);
    }

    public Coord Neighbor(int direction)
    {
        return Add(Direction(direction));
    }

    public static List<Coord> Coord_Ring(int radius)
    {
        List<Coord> coords = new List<Coord>();
        if (radius == 0)
        {
            coords.Add(new Coord(0, 0, 0));
        }
        else
        {
            Coord coord = Coord.Direction(4).Scale(radius);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < radius; j++)
                {
                    coords.Add(coord);
                    coord = coord.Neighbor(i);
                }
            }
        }

        return coords;
    }

    public static List<Coord> Coord_Hex()
    {
        List<Coord> coords = new List<Coord>();
        for (int i = 0; i <= Grid.radius; i++)
        {
            coords.AddRange(Coord_Ring(i));
        }

        return coords;
    }
}

public class Vertex_Hex : Vertex
{
    public readonly Coord coord;

    public Vertex_Hex(Coord coord)
    {
        this.coord = coord;
        initialPosition = coord.worldPosition;
        currentPosition = initialPosition;
    }

    public static void Hex(List<Vertex_Hex> vertices, int radius)
    {
        foreach (Coord coord in Coord.Coord_Hex())
        {
            vertices.Add(new Vertex_Hex(coord));
        }
    }

    public static List<Vertex_Hex> GrabRing(int radius, List<Vertex_Hex> vertices)
    {
        if (radius == 0)
            return vertices.GetRange(0, 1);
        return vertices.GetRange(radius * (radius - 1) * 3 + 1, radius * 6);
    }
}

public class Vertex_Mid : Vertex
{
    public Vertex_Mid(Edge edge, List<Vertex_Mid> mids)
    {
        Vertex_Hex a = edge.hexes.ToArray()[0];
        Vertex_Hex b = edge.hexes.ToArray()[1];

        mids.Add(this);
        initialPosition = (a.initialPosition + b.initialPosition) / 2;
        currentPosition = initialPosition;
    }
}

public class Vertex_Center : Vertex
{
}

public class Vertex_TriangleCenter : Vertex_Center
{
    public Vertex_TriangleCenter(Triangle triangle)
    {
        initialPosition = (triangle.a.initialPosition + triangle.b.initialPosition + triangle.c.initialPosition) / 3;
        currentPosition = initialPosition;
    }
}

public class Vertex_QuadCenter : Vertex_Center
{
    public Vertex_QuadCenter(Quad quad)
    {
        initialPosition = (quad.a.initialPosition + quad.b.initialPosition + quad.c.initialPosition + quad.d.initialPosition) / 4;
        currentPosition = initialPosition;
    }
}