using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Cylindre : MonoBehaviour
{
    public float rayon = 1f;
    public float hauteur = 2f;
    [Min(3)]public int nbMeridiens = 16;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh m = Cilyndre(rayon, hauteur, nbMeridiens);
        MeshColor.ColorTriangle(m);
        GetComponent<MeshFilter>().mesh = m;
        GetComponent<MeshRenderer>().material = MeshColor.MaterialCouleur();
    }

    public static Mesh Cilyndre(float rayon, float hauteur, int nbMeridiens)
    {
        Mesh cylindre = new Mesh();

        var vertices = new List<Vector3>();
        var normales = new List<Vector3>();
        var uv = new List<Vector2>();
        var triangle = new List<int>();

        int m = nbMeridiens;
        float angle = 2f * Mathf.PI / m;

        for (int i = 0; i <= m; i++)
        {
            float theta = i * angle;
            float cos = Mathf.Cos(theta);
            float sin = Mathf.Sin(theta);

            vertices.Add(new Vector3(rayon * cos, 0f, rayon * sin));
            vertices.Add(new Vector3(rayon * cos, hauteur, rayon * sin));

            normales.Add(new Vector3(cos, 0f, sin));
            normales.Add(new Vector3(cos, 0f, sin));

            uv.Add(new Vector2((float)i / m, 0f));
            uv.Add(new Vector2((float)i / m, 1f));
        }

        for(int i = 0; i< m; i++)
        {
            int basGauche = 2 * i;
            int hautGauche = 2 * i + 1;
            int basDroite = 2 * i + 2;
            int hautDroite = 2 * i + 3;

            triangle.Add(basGauche);
            triangle.Add(hautGauche);
            triangle.Add(basDroite);

            triangle.Add(basDroite);
            triangle.Add(hautGauche);
            triangle.Add(hautDroite);
        }

        addCircle(vertices, normales, uv, triangle, rayon, hauteur, m, true);
        addCircle(vertices, normales, uv, triangle, rayon, 0f, m, false);

        cylindre.SetVertices(vertices);
        cylindre.SetNormals(normales);
        cylindre.SetUVs(0, uv);
        cylindre.SetTriangles(triangle, 0);

        return cylindre;
    }

    static void addCircle(List<Vector3> vertices, List<Vector3> normales, List<Vector2> uv, List<int> triangle, float rayon, float y , float m, bool estHaut)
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

        for(int i = 0; i<m; i++)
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
