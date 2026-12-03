using UnityEngine;

public class SequenceB_Global : MonoBehaviour {
    void Start() {
        transform.Rotate(0f, 0f, 45f);

        GameObject globalParent = new GameObject("Global_Parent");
        globalParent.transform.position = transform.position;
        transform.SetParent(globalParent.transform);

        globalParent.transform.localScale = new Vector3(2f, 1f, 1f);
    }
}
