using System;
using System.Drawing;
using UnityEngine;

public class DrawRectangle : MonoBehaviour
{
    public Material lineMaterial;
    public Vector2 pos;
    public float zPos;
    public Vector3 size = new Vector3(1f, 5f, 1f);

    private void OnPostRender()
    {
        if (lineMaterial == null)
        {
            Debug.Log("No material added");
            return;
        }

        lineMaterial.SetPass(0);
        GL.PushMatrix();
        GL.Begin(GL.LINES);

        DrawnColumn();

        GL.End();
        GL.PopMatrix();
    }

    private void DrawnColumn()
    {
        float hx = size.x / 2f;
        float hy = size.y / 2f;
        float hz = size.z / 2f;

        float frontZ = PerspectiveCamera.Instance.GetPerspective(zPos + hz);
        float backZ = PerspectiveCamera.Instance.GetPerspective(zPos - hz);

        //Front Face

        Vector2[] front = new Vector2[]
        {
            pos + new Vector2(-hx, -hy) * frontZ,
            pos + new Vector2(hx, -hy) * frontZ,
            pos + new Vector2(hx, hy) * frontZ,
            pos + new Vector2(-hx, hy) * frontZ,
        };

        //Back Face

        Vector2[] back = new Vector2[]
        {
            pos + new Vector2(-hx, -hy) * backZ,
            pos + new Vector2( hx, -hy) * backZ,
            pos + new Vector2( hx,  hy) * backZ,
            pos + new Vector2(-hx,  hy) * backZ,
        };

        QuadEdges(front);
        QuadEdges(back);

        for (int i = 0; i < 4; i++)
        {
            GL.Vertex(front[i]);
            GL.Vertex(back[i]);
        }
    }
    
    private void QuadEdges(Vector2[] points)
    {
        for (int i = 0; i < 4; i++)
        {
            GL.Vertex(points[i]);
            GL.Vertex(points[(i + 1) % 4]);
        }
    }
}
