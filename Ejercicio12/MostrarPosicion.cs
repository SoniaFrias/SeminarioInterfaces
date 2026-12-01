using UnityEngine;

public class MostrarPosicion : MonoBehaviour
{
  private Matrix4x4 _matrizModelo;

  private void Update() {
    _matrizModelo = transform.localToWorldMatrix;
  }

  private void OnGUI() {
    GUIStyle estilo = new GUIStyle(GUI.skin.box);
    estilo.fontSize = 16;
    estilo.alignment = TextAnchor.UpperLeft;
    estilo.normal.textColor = Color.white;
    estilo.padding = new RectOffset(12, 12, 12, 12);

    string texto = $"Objeto: {gameObject.name}\n" +
                   $"Position: {transform.position.ToString("F2")}\n" +
                   $"Rotation: {transform.eulerAngles.ToString("F1")}\n" +
                   $"Scale: {transform.localScale.ToString("F2")}\n\n" +
                   $"transform.localToWorldMatrix:\n{_matrizModelo.ToString("F3")}";

    GUI.Box(new Rect(20, 20, 420, 250), texto, estilo);
  }
}

