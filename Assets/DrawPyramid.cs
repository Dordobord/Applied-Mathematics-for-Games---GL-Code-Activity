using System;
using UnityEngine;

public class DrawPyramid : MonoBehaviour
{
    public Material lineMaterial;
    public Vector2 pos;
    public float zPos = 3f;
    public float baseSize = 1.5f;
    public float height = 2f;

    private void OnPostRender()
    {
        if (lineMaterial == null)
        {
            Debug.LogError("Please assign a material!");
            return;
        }

        lineMaterial.SetPass(0);
        GL.PushMatrix();
        GL.Begin(GL.LINES);

        Draw3DPyramid();

        GL.End();
        GL.PopMatrix();
    }

    private void Draw3DPyramid()
    {
        float baseZ = zPos + baseSize * .5f;
        float topZ = zPos - height * .5f;

        float baseScale = PerspectiveCamera.Instance.GetPerspective(baseZ);
        float topScale = PerspectiveCamera.Instance.GetPerspective(topZ);

        Vector2[] baseVertices = new Vector2[4]
        {
            (pos + new Vector2(-1, -1) * baseSize) * baseScale,
            (pos + new Vector2(1, -1) * baseSize) * baseScale,
            (pos + new Vector2(1, 1) * baseSize) * baseScale,
            (pos + new Vector2(-1, 1) * baseSize) * baseScale,
        };

        Vector2 top = (pos + new Vector2(0, 0)) * topScale;

        for (int i = 0; i < 4; i++)
        {
            int next = (i + 1) % 4;
            GL.Vertex(baseVertices[i]);
            GL.Vertex(baseVertices[next]);
        }
        
        for (int i = 0;i < 4; i++)
        {
            GL.Vertex(baseVertices[i]);
            GL.Vertex(top);
        }
    }
}

