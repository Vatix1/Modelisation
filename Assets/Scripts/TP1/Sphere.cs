using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class M_Sphere : MonoBehaviour
{
    public float rayon = 1.0f;
    [Min(2)] public int nbParalleles = 12;
    [Min(3)] public int nbMeridiens = 24;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh m = Sphere(rayon, nbParalleles, nbMeridiens);
        MeshColor.ColorTriangle(m);
        GetComponent<MeshFilter>().mesh = m;
        GetComponent<MeshRenderer>().material = MeshColor.MaterialCouleur();
    }

    public static Mesh Sphere(float rayon, int nbParalleles, int nbMeridiens)
    {
        Mesh sphere = new Mesh();

        int lignes = nbParalleles + 1;
        int colonne = nbMeridiens + 1;

        var vertices = new Vector3[lignes * colonne];
        var normales = new Vector3[lignes * colonne];
        var uv = new Vector2[lignes * colonne];

        for (int i = 0; i < lignes; i++)
        {
            float p = (float)i / nbParalleles;
            float phi = -Mathf.PI / 2f + p * Mathf.PI;
            float cosPhi = Mathf.Cos(phi);
            float sinPhi = Mathf.Sin(phi);

            for (int j = 0; j < colonne; j++)
            {
                float m = (float)j / nbMeridiens;
                float theta = m * 2f * Mathf.PI;
                Vector3 dir = new Vector3(cosPhi * Mathf.Cos(theta), sinPhi, cosPhi * Mathf.Sin(theta));
                int a = i * colonne + j;
                vertices[a] = rayon * dir;
                normales[a] = dir;
                uv[a] = new Vector2(m, p);
            }
        }

        var triangles = new List<int>();

        for (int i = 0; i < nbParalleles; i++)
        {
            for (int j = 0; j < nbMeridiens; j++)
            {
                int basGauche = i * colonne + j;
                int basDroite = basGauche + 1;
                int hautGauche = basGauche + colonne;
                int hautDroite = hautGauche + 1;

                if (i != 0)
                {
                    triangles.Add(basGauche);
                    triangles.Add(hautDroite);
                    triangles.Add(basDroite);
                }
                if (i != nbParalleles - 1)
                {
                    triangles.Add(basGauche);
                    triangles.Add(hautGauche);
                    triangles.Add(hautDroite);
                }


            }

        }
        sphere.vertices = vertices;
        sphere.normals = normales;
        sphere.uv = uv;
        sphere.SetTriangles(triangles, 0);

        return sphere;
    }
}
