using UnityEngine;

[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class Plane : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Mesh plane = new Mesh();

        plane.vertices = new Vector3[]
        {
            //triangle 1
            new Vector3(0,0,0),
            new Vector3(0,1,0),
            new Vector3(1,0,0),
            //triangle 2
            new Vector3(1,0,0),
            new Vector3(0,1,0),
            new Vector3(1,1,0)
        };

        plane.triangles = new int[] 
        { 
            0, 1, 2,
            3, 4, 5
        };

        plane.colors = new Color[]
        {
            Color.red,Color.red,Color.red,
            Color.blue,Color.blue,Color.blue
        };

        plane.RecalculateNormals();
        GetComponent<MeshFilter>().mesh = plane;
        GetComponent<MeshRenderer>().material = new Material(Shader.Find("Sprites/Default"));
    }
}
