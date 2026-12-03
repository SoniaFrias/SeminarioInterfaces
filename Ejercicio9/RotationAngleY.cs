using UnityEngine;

public class RotationAngleY : MonoBehaviour {
    void Start() {
        Quaternion rotationY = Quaternion.AngleAxis(60f, Vector3.up);
        transform.rotation = rotationY * transform.rotation;
    }
}
