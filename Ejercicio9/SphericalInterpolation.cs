using UnityEngine;

public class SphericalInterpolation : MonoBehaviour {
    private Quaternion initialRotation;
    private Quaternion finalRotation;

    void Start() {
        initialRotation = transform.rotation;
        // Giro de 90º en X como destino
        finalRotation = Quaternion.AngleAxis(90f, Vector3.right);
    }

    void Update() {
        float t = Mathf.PingPong(Time.time * 0.5f, 1f);
        transform.rotation = Quaternion.Slerp(initialRotation, finalRotation, t);
    }
}
