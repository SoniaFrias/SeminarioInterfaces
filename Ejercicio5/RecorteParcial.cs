using UnityEngine;

public class RecorteParcial : MonoBehaviour
{
    public Transform esfera;      
    public float radio = 1f;
    void Start()
    {
        Camera cam = GetComponent<Camera>();
        float d = Vector3.Dot(esfera.position - transform.position, transform.forward);
        cam.nearClipPlane = d - radio * 0.5f;   
        cam.farClipPlane  = d + 100f;
    }
}