using System;
using UnityEngine;

public class DrawCylinder : MonoBehaviour
{
    public Material lineMaterial;
    public Vector2 pos;
    public float zPos = 3f;
    public float height = 3f;
    public float radius = 1f;
    public int segments = 12;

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

        Draw3DCircle();
        
        GL.End();
        GL.PopMatrix();
    }

    private void Draw3DCircle()
    {
        float half = height / 2f;

        float topZ = zPos - half;
        float bottomZ = zPos + half;

        float topScale = PerspectiveCamera.Instance.GetPerspective(topZ);
        float bottomScale = PerspectiveCamera.Instance.GetPerspective(bottomZ);

        Vector2[] topPart = new Vector2[segments];
        Vector2[] bottomPart = new Vector2[segments];

        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;

            Vector2 circlePoint = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

            topPart[i] = (pos + circlePoint) * topScale;
            bottomPart[i] = (pos + circlePoint) * bottomScale;

            //topPart[i] = pos + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius) * topScale;
            //bottomPart[i] = pos + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius) * bottomScale;
        }

        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;

            GL.Vertex(topPart[i]);
            GL.Vertex(topPart[next]);

            GL.Vertex(bottomPart[i]);
            GL.Vertex(bottomPart[next]);

            GL.Vertex(topPart[i]);
            GL.Vertex(bottomPart[i]);
        }
    }
}
