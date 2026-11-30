using UnityEngine;

public class Fov : MonoBehaviour
{   
    void Start()
    {
        Camera.main.fieldOfView = 3f;
    }
}