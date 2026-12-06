using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class MeshLoad : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static Mesh ChargerOFFDepuisFichier(string chemin)
    {
        return ReadOFF(File.ReadAllText(chemin));
    }

    public static Mesh ChargerOFFDepuisTextAsset(TextAsset asset)
    {
        return ReadOFF(asset.text);
    }

    public static Mesh ReadOFF(string name)
    {
        var mot = new List<string>();
        foreach (string line in name.Split('\n'))
        {
            string l = line;
            int id = l.IndexOf('#');
            if (id >= 0)
                l = l.Substring(0, id);
            foreach (string m in l.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries))
                mot.Add(m);
        }

        int pos = 0;

        if (mot.Count == 0 || mot[pos++] != "OFF")
            throw new System.FormatException("Fichier OFF invalide");

        int nbSommet = int.Parse(mot[pos++], CultureInfo.InvariantCulture);
        int nbFace = int.Parse(mot[pos++], CultureInfo.InvariantCulture);
        pos++;

        var sommet = new Vector3[nbSommet];
        for (int i = 0; i<nbSommet; i++)
        {
            float x = float.Parse(mot[pos++], CultureInfo.InvariantCulture);
            float y = float.Parse(mot[pos++], CultureInfo.InvariantCulture);
            float z = float.Parse(mot[pos++], CultureInfo.InvariantCulture);
            sommet[i] = new Vector3(x, y, z);
        }

        var triangle = new List<int>();
        for (int t = 0; t<nbFace; t++)
        {
            int f = int.Parse(mot[pos++], CultureInfo.InvariantCulture);
            var i = new int[f];
            for (int k = 0; k < f; k++)
            {
                i[k] = int.Parse(mot[pos++], CultureInfo.InvariantCulture);
            }
            for (int k = 1; k < f-1; k++)
            {
                triangle.Add(i[0]);
                triangle.Add(i[k]);
                triangle.Add(i[k+1]);
            }
        }
        if (triangle.Count % 3 != 0)
            Debug.Log("Liste d'indices invalide : " + triangle.Count);

        Debug.Log($"{nbSommet} sommets, {nbFace} faces, {triangle.Count / 3} triangles");
        Mesh mesh = new Mesh();
        mesh.vertices = sommet;
        mesh.SetTriangles(triangle, 0);
        CenterMesh(mesh);
        Normalize(mesh);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    public static Vector3 CenterMesh(Mesh mesh)
    {
        Vector3[] ver = mesh.vertices;
        if (ver.Length == 0)
        {
            return Vector3.zero;
        }

        Vector3 somme = Vector3.zero;
        for (int i = 0; i < ver.Length; i++)
        {
            somme += ver[i];
        }

        Vector3 center = somme / ver.Length;
        for (int i = 0; i < ver.Length; i++)
        {
            ver[i] -= center;
        }

        mesh.vertices = ver;
        mesh.RecalculateBounds();

        return center;
    }

    public static float Normalize(Mesh mesh)
    {
        Vector3[] ver = mesh.vertices;
        float max = 0f;
        for (int i = 0; i < ver.Length; i++)
        {
            max = Mathf.Max(max,
                            Mathf.Abs(ver[i].x),
                            Mathf.Abs(ver[i].y),
                            Mathf.Abs(ver[i].z));
        }
        
        for (int i=0; i < ver.Length; i++)
        {
            ver[i] /= max;
        }
        mesh.vertices = ver;
        mesh.RecalculateBounds();

        return max;
    }
}
