using UnityEngine;

public class RecorteTotal : MonoBehaviour
{
    public Transform esfera;      
    void Start()
    {
        Camera cam = GetComponent<Camera>();
        float d = Vector3.Dot(esfera.position - transform.position, transform.forward);
        float radio = 1f;
        cam.nearClipPlane = d + radio + 0.5f;   
        cam.farClipPlane  = cam.nearClipPlane + 100f;
    }
}