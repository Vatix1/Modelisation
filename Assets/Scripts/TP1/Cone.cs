using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class M_Cone : MonoBehaviour
{
    public float rayon = 1f;
    public float hauteur = 2f;
    public float tronc = 2f;

    [Min(3)] public int nbMeridiens = 24;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh m = Cone(rayon, hauteur, tronc, nbMeridiens);
        MeshColor.ColorTriangle(m);
        GetComponent<MeshFilter>().mesh = m;
        GetComponent<MeshRenderer>().material = MeshColor.MaterialCouleur();
    }

    public static Mesh Cone(float rayon, float hauteur, float tronc, int nbMeridiens)
    {
        Mesh cone = new Mesh();

        int n = nbMeridiens;
        float pas = 2f * Mathf.PI / n;

        float coupe = Mathf.Clamp(tronc, 0.0001f, hauteur);
        bool pointe = coupe >= hauteur - 1e-5f;
        float rayonHaut = pointe ? 0f : rayon * (1f - coupe / hauteur);

        var vertices = new List<Vector3>();
        var normales = new List<Vector3>();
        var uv = new List<Vector2>();
        var triangles = new List<int>();

        for (int i = 0; i <= n; i++)
        {
            float theta = i * pas;
            float cos = Mathf.Cos(theta);
            float sin = Mathf.Sin(theta);

            Vector3 normale = new Vector3(hauteur * cos, rayon, hauteur * sin).normalized;

            vertices.Add(new Vector3(rayon * cos, 0f, rayon * sin));
            vertices.Add(new Vector3(rayonHaut * cos, coupe, rayonHaut * sin));

            normales.Add(normale);
            normales.Add(normale);

            uv.Add(new Vector2((float)i / n, 0f));
            uv.Add(new Vector2((float)i / n, 1f));
        }

        for (int i = 0; i < n; i++)
        {
            int basGauche = 2 * i;
            int hautGauche = 2 * i + 1;
            int basDroite = 2 * i + 2;
            int hautDroite = 2 * i + 3;

            triangles.Add(basGauche);
            triangles.Add(hautGauche);
            triangles.Add(basDroite);

            if (!pointe)
            {
                triangles.Add(basDroite);
                triangles.Add(hautGauche);
                triangles.Add(hautDroite);
            }
        }

        addCircle(vertices, normales, uv, triangles, rayon, 0f, n, false);
        if (!pointe)
        {
            addCircle(vertices, normales, uv, triangles, rayonHaut, coupe, n, true);
        }

        cone.SetVertices(vertices);
        cone.SetNormals(normales);
        cone.SetUVs(0, uv);
        cone.SetTriangles(triangles, 0);

        return cone;
    }

    static void addCircle(List<Vector3> vertices, List<Vector3> normales, List<Vector2> uv, List<int> triangle, float rayon, float y, float m, bool estHaut)
    {
        Vector3 normale = estHaut ? Vector3.up : Vector3.down;
        float angle = 2f * Mathf.PI / m;

        int centre = vertices.Count;
        vertices.Add(new Vector3(0f, y, 0f));
        normales.Add(normale);
        uv.Add(new Vector2(0.5f, 0.5f));

        int debutCercle = vertices.Count;
        for (int i = 0; i < m; i++)
        {
            float theta = i * angle;
            float cos = Mathf.Cos(theta);
            float sin = Mathf.Sin(theta);

            vertices.Add(new Vector3(rayon * cos, y, rayon * sin));
            normales.Add(normale);
            uv.Add(new Vector2(0.5f + 0.5f * cos, 0.5f + 0.5f * sin));
        }

        for (int i = 0; i < m; i++)
        {
            int a = debutCercle + i;
            int b = (int)(debutCercle + (i + 1) % m);

            if (estHaut)
            {
                triangle.Add(centre);
                triangle.Add(b);
                triangle.Add(a);
            }
            else
            {
                triangle.Add(centre);
                triangle.Add(a);
                triangle.Add(b);
            }
        }
    }
}
