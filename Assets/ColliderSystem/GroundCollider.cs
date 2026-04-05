using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCollider : MonoBehaviour
{
    public void CreateCollider(Grid grid)
    {
        foreach (SubQuad subQuad in grid.subQuads)
        {
            Vector3[] meshVertices = new Vector3[]
            {
                subQuad.a.currentPosition,
                subQuad.b.currentPosition,
                subQuad.c.currentPosition,
                subQuad.d.currentPosition,
            };
            int[] meshTriangles = new[]
            {
                0, 1, 2,
                0, 2, 3,
            };

            Mesh mesh = new Mesh();
            mesh.vertices = meshVertices;
            mesh.triangles = meshTriangles;
            GameObject groundQuadCollider = new GameObject("QuadCollider_" + grid.subQuads.IndexOf(subQuad), typeof(MeshCollider), typeof(GroundCollider_Quad));
            groundQuadCollider.transform.SetParent(transform);
            groundQuadCollider.transform.localPosition = Vector3.up * Grid.cellSize * 0.5f;
            groundQuadCollider.GetComponent<MeshCollider>().sharedMesh = mesh;
            groundQuadCollider.GetComponent<GroundCollider_Quad>().subQuad = subQuad;
            groundQuadCollider.layer = LayerMask.NameToLayer("GroundCollider");
        }
    }
}

public class GroundCollider_Quad : MonoBehaviour
{
    public SubQuad subQuad;
}