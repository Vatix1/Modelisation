using UnityEngine;

public class MeshColor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static void ColorTriangle( Mesh mesh)
    {
        int[] tri = mesh.triangles;
        Vector3[] ver = mesh.vertices;
        Vector2[] uv = mesh.uv;
        bool aUV = uv.Length == ver.Length;

        var nbv = new Vector3[tri.Length];
        var nbuv = new Vector2[tri.Length];
        var nbc = new Color[tri.Length];
        var nbt = new int[tri.Length];

        for (int t=0; t < tri.Length; t += 3)
        {
            Color couleur = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.8f, 1f);

            for (int k=0; k < 3; k++)
            {
                int i = t + k;
                nbv[i] = ver[tri[i]];
                nbuv[i] = aUV ? uv[tri[i]] : Vector2.zero;
                nbc[i] = couleur;
                nbt[i] = i;
            }
        }

        mesh.Clear();
        mesh.vertices = nbv;
        mesh.colors = nbc;
        mesh.triangles = nbt;
        mesh.RecalculateNormals();
    }

    public static Material MaterialCouleur()
    {
        return new Material(Shader.Find("Sprites/Default"));
    }
}
