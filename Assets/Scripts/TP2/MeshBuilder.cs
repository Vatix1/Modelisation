using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MeshBuilder : MonoBehaviour
{

    public string fichieroff;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, fichieroff);
        Mesh m = MeshLoad.ChargerOFFDepuisFichier(fichieroff);
        //MeshColor.ColorTriangle(m);
        GetComponent<MeshRenderer>().material = MeshColor.MaterialCouleur();
        GetComponent<MeshFilter>().mesh = m;
    }
}
