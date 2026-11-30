using UnityEngine;

public class Orthographic : MonoBehaviour
{
    void Start()
    {
        Camera cam = Camera.main;
        cam.orthographic = true;       
        cam.orthographicSize = 5f;    
    }

}
