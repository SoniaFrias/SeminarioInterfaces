using UnityEngine;

public class RotationLookAt : MonoBehaviour {
    public Transform objective;

    void Start() {
        Vector3 direction = objective.position - transform.position;
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
