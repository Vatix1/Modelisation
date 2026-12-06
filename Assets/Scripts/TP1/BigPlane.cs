using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class BigPlane : MonoBehaviour
{

    public int nbLignes = 6;
    public int NbColonnes = 4;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh bigplane = new Mesh();

        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        var colors = new List<Color>();

        for (int l = 0; l< nbLignes; l++)
        {
            for (int c = 0; c< NbColonnes; c++)
            {
                Vector3 basGauche = new Vector3(c * 1f, l * 1f, 0);
                Vector3 hautGauche = new Vector3(c * 1f, (l+1) * 1f, 0);
                Vector3 basDroite = new Vector3((c+1) * 1f, l * 1f, 0);
                Vector3 hautDroite = new Vector3((c + 1) * 1f, (l + 1) * 1f, 0);

                addTriangle(vertices, triangles, colors, basGauche, hautGauche, basDroite);
                addTriangle(vertices, triangles, colors, basDroite, hautGauche, hautDroite);
            }
        }

        bigplane.SetVertices(vertices);
        bigplane.SetTriangles(triangles, 0);
        bigplane.SetColors(colors);

        bigplane.RecalculateNormals();
        GetComponent<MeshFilter>().mesh = bigplane;
        GetComponent<MeshRenderer>().material = new Material(Shader.Find("Sprites/Default"));

    }

    void addTriangle(List<Vector3> v3, List<int> tri, List<Color> col, Vector3 s1, Vector3 s2, Vector3 s3)
    {
        int vecteurCount = v3.Count;
        v3.Add(s1);
        v3.Add(s2);
        v3.Add(s3);

        Color couleur = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.8f, 1f);

        col.Add(couleur);
        col.Add(couleur);
        col.Add(couleur);

        tri.Add(vecteurCount);
        tri.Add(vecteurCount+1);
        tri.Add(vecteurCount+2);

    }
}
