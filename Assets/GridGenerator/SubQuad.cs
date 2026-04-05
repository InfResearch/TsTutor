using System.Collections.Generic;
using UnityEngine;

public class SubQuad
{
    public readonly Vertex_Hex a;
    public readonly Vertex_Mid b;
    public readonly Vertex_Center c;
    public readonly Vertex_Mid d;
    public List<SubQuad_Cube> subQuad_Cubes = new List<SubQuad_Cube>();

    public SubQuad(Vertex_Hex a, Vertex_Mid b, Vertex_Center c, Vertex_Mid d, List<SubQuad> subQuads)
    {
        this.a = a;
        this.b = b;
        this.c = c;
        this.d = d;

        subQuads.Add(this);
    }

    public void CalculateRelaxOffset()
    {
        Vector3 center = (a.currentPosition + b.currentPosition + c.currentPosition + d.currentPosition) / 4f;
        Vector3 vector_a = (a.currentPosition
                            + Quaternion.AngleAxis(-90, Vector3.up) * (b.currentPosition - center) + center
                            + Quaternion.AngleAxis(-180, Vector3.up) * (c.currentPosition - center) + center
                            + Quaternion.AngleAxis(-270, Vector3.up) * (d.currentPosition - center) + center) / 4f;

        Vector3 vector_b = Quaternion.AngleAxis(90, Vector3.up) * (vector_a - center) + center;
        Vector3 vector_c = Quaternion.AngleAxis(180, Vector3.up) * (vector_a - center) + center;
        Vector3 vector_d = Quaternion.AngleAxis(270, Vector3.up) * (vector_a - center) + center;

        a.offset += (vector_a - a.currentPosition) * 0.1f;
        b.offset += (vector_b - b.currentPosition) * 0.1f;
        c.offset += (vector_c - c.currentPosition) * 0.1f;
        d.offset += (vector_d - d.currentPosition) * 0.1f;
    }

    public Vector3 GetCenterPosition()
    {
        return (a.currentPosition + b.currentPosition + c.currentPosition + d.currentPosition) / 4f;
    }

    public Vector3 GetMid_ab()
    {
        return (a.currentPosition + b.currentPosition) / 2f;
    }

    public Vector3 GetMid_bc()
    {
        return (b.currentPosition + c.currentPosition) / 2f;
    }

    public Vector3 GetMid_cd()
    {
        return (c.currentPosition + d.currentPosition) / 2f;
    }

    public Vector3 GetMid_ad()
    {
        return (a.currentPosition + d.currentPosition) / 2f;
    }
}

public class SubQuad_Cube
{
    public readonly SubQuad subQuad;
    public readonly int y;
    public readonly Vector3 centerPosition;
    public readonly Vertex_Y[] vertex_Ys = new Vertex_Y[8];
    public string bit = "00000000";
    public string pre_bit = "00000000";

    public SubQuad_Cube(SubQuad subQuad, int y)
    {
        this.subQuad = subQuad;
        this.y = y;
        centerPosition = subQuad.GetCenterPosition() + Vector3.up * Grid.cellHeight * (y + 0.5f);

        vertex_Ys[0] = subQuad.a.vertex_Ys[y + 1];
        vertex_Ys[1] = subQuad.b.vertex_Ys[y + 1];
        vertex_Ys[2] = subQuad.c.vertex_Ys[y + 1];
        vertex_Ys[3] = subQuad.d.vertex_Ys[y + 1];
        vertex_Ys[4] = subQuad.a.vertex_Ys[y];
        vertex_Ys[5] = subQuad.b.vertex_Ys[y];
        vertex_Ys[6] = subQuad.c.vertex_Ys[y];
        vertex_Ys[7] = subQuad.d.vertex_Ys[y];

        foreach (Vertex_Y vertex_Y in vertex_Ys)
        {
            vertex_Y.subQuad_Cubes.Add(this);
        }
    }

    public void UpdateBit()
    {
        pre_bit = bit;
        string result = "";
        if (vertex_Ys[0].isActive) result += "1";
        else result += "0";
        if (vertex_Ys[1].isActive) result += "1";
        else result += "0";
        if (vertex_Ys[2].isActive) result += "1";
        else result += "0";
        if (vertex_Ys[3].isActive) result += "1";
        else result += "0";
        if (vertex_Ys[4].isActive) result += "1";
        else result += "0";
        if (vertex_Ys[5].isActive) result += "1";
        else result += "0";
        if (vertex_Ys[6].isActive) result += "1";
        else result += "0";
        if (vertex_Ys[7].isActive) result += "1";
        else result += "0";

        bit = result;
    }
}