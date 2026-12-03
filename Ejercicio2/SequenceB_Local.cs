using UnityEngine;

public class SequenceB_Local : MonoBehaviour {
    void Start() {
        transform.Rotate(0f, 0f, 45f);
        transform.localScale = new Vector3(2f, 1f, 1f);
    }
}
