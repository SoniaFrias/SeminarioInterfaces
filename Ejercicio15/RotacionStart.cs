using UnityEngine;

public class RotacionStart : MonoBehaviour {
  public Vector3 AngulosRotacion = new Vector3(0f, 45f, 0f);

  private Vector3 _rotacionAntes;
  private Vector3 _rotacionDespues;
  private Matrix4x4 _matrizAntes;
  private Matrix4x4 _matrizDespues;

  private void Start() {
    _rotacionAntes = transform.eulerAngles;
    _matrizAntes = transform.localToWorldMatrix;

    transform.Rotate(AngulosRotacion);

    _rotacionDespues = transform.eulerAngles;
    _matrizDespues = transform.localToWorldMatrix;

    Debug.Log($"Objeto: {gameObject.name} | Rotación aplicada: {AngulosRotacion}\n\n" +
              $"ANTES (localToWorldMatrix):\n{_matrizAntes.ToString("F3")}\n" +
              $"DESPUÉS (localToWorldMatrix):\n{_matrizDespues.ToString("F3")}");
  }

  private void OnGUI() {
    GUIStyle estilo = new GUIStyle(GUI.skin.box);
    estilo.fontSize = 15;
    estilo.alignment = TextAnchor.UpperLeft;
    estilo.normal.textColor = Color.white;
    estilo.padding = new RectOffset(12, 12, 12, 12);

    string cajaIzq = $"Objeto: {gameObject.name}\n" +
                     $"Rotación inicial: {_rotacionAntes.ToString("F0")}\n\n" +
                     $"ANTES (localToWorldMatrix):\n{_matrizAntes.ToString("F3")}";

    string cajaDer = $"Rotación aplicada: {AngulosRotacion.ToString("F0")}\n" +
                     $"Rotación final: {_rotacionDespues.ToString("F0")}\n\n" +
                     $"DESPUÉS (localToWorldMatrix):\n{_matrizDespues.ToString("F3")}";

    GUI.Box(new Rect(20, 20, 340, 200), cajaIzq, estilo);
    GUI.Box(new Rect(375, 20, 340, 200), cajaDer, estilo);
  }
}