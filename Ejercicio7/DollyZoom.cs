using UnityEngine;

public class DollyZoom : MonoBehaviour
{   
    public Transform sujeto;
    public float anchoSujeto = 2f;
    [Range(10, 90)] public float fov = 60f;
    void Update()
    {
        Camera cam = GetComponent<Camera>();
        cam.fieldOfView = fov;
        float dist = anchoSujeto / (2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
        transform.position = sujeto.position - transform.forward * dist;
    }
}