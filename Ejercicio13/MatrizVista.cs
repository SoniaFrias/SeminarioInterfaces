using UnityEngine;

public class MatrizVista : MonoBehaviour
{
    void Start()
    {
        Matrix4x4 V = Camera.main.worldToCameraMatrix;
        Debug.Log(V);
    }
}
