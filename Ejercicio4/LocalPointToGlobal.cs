using UnityEngine;

public class LocalPointToGlobal : MonoBehaviour {
    void Start() {
        Vector3 localPoint = new Vector3(1f, 1f, 1f);
        Vector3 globalPoint = transform.TransformPoint(localPoint);
        
        Debug.Log("Punto local:" + localPoint);
        Debug.Log("Punto en espacio global: " + globalPoint);
    }
}
