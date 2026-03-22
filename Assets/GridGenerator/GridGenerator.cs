using System;
using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] private int radius = 5;

    [SerializeField] public float cellSize = 1;
    [SerializeField] public int relaxTimes = 1;
    private Grid grid;

    private void Awake()
    {
        grid = new Grid(radius, cellSize, relaxTimes);
    }

    private void OnDrawGizmos()
    {
        if (grid != null)
        {
            foreach (var vertex in grid.hexes)
            {
                Gizmos.DrawSphere(vertex.currentPosition, 0.2f);
            }

            Gizmos.color = Color.yellow;
            foreach (var triangle in grid.triangles)
            {
                Gizmos.DrawLine(triangle.a.currentPosition, triangle.b.currentPosition);
                Gizmos.DrawLine(triangle.b.currentPosition, triangle.c.currentPosition);
                Gizmos.DrawLine(triangle.c.currentPosition, triangle.a.currentPosition);
            }
            
            Gizmos.color = Color.green;
            foreach (var quad in grid.quads)
            {
                Gizmos.DrawLine(quad.a.currentPosition, quad.b.currentPosition);
                Gizmos.DrawLine(quad.b.currentPosition, quad.c.currentPosition);
                Gizmos.DrawLine(quad.c.currentPosition, quad.d.currentPosition);
                Gizmos.DrawLine(quad.a.currentPosition, quad.d.currentPosition);
            }

            Gizmos.color = Color.red;
            foreach (var mid in grid.mids)
            {
                Gizmos.DrawSphere(mid.currentPosition, 0.15f);
            }

            Gizmos.color = Color.cyan;
            foreach (var center in grid.centers)
            {
                Gizmos.DrawSphere(center.currentPosition, 0.15f);
            }

            Gizmos.color = Color.white;
            foreach (var subQuad in grid.subQuads)
            {
                Gizmos.DrawLine(subQuad.a.currentPosition, subQuad.b.currentPosition);
                Gizmos.DrawLine(subQuad.b.currentPosition, subQuad.c.currentPosition);
                Gizmos.DrawLine(subQuad.c.currentPosition, subQuad.d.currentPosition);
                Gizmos.DrawLine(subQuad.a.currentPosition, subQuad.d.currentPosition);
            }
        }
    }
}