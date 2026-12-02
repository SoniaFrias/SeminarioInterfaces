using UnityEngine;

public class CalcularMatrizMvp : MonoBehaviour {
  private Matrix4x4 _model;
  private Matrix4x4 _view;
  private Matrix4x4 _projection;
  private Matrix4x4 _mvp;

  private void Start() {
    Camera camara = Camera.main;

    _model = transform.localToWorldMatrix;
    _view = camara.worldToCameraMatrix;
    _projection = camara.projectionMatrix;
    _mvp = _projection * _view * _model;

    Debug.Log($"Objeto: {gameObject.name}\n\n" +
              $"Model (M):\n{_model.ToString("F3")}\n" +
              $"View (V):\n{_view.ToString("F3")}\n" +
              $"Projection (P):\n{_projection.ToString("F3")}\n" +
              $"MVP (P * V * M):\n{_mvp.ToString("F3")}");
  }

  private void OnGUI() {
    GUIStyle estilo = new GUIStyle(GUI.skin.box);
    estilo.fontSize = 15;
    estilo.alignment = TextAnchor.UpperLeft;
    estilo.normal.textColor = Color.white;
    estilo.padding = new RectOffset(12, 12, 12, 12);

    string cajaIzq = $"Objeto: {gameObject.name}\n\n" +
                     $"Model (M):\n{_model.ToString("F3")}\n" +
                     $"View (V):\n{_view.ToString("F3")}";

    string cajaDer = $"\n\nProjection (P):\n{_projection.ToString("F3")}\n" +
                     $"MVP (P * V * M):\n{_mvp.ToString("F3")}";

    GUI.Box(new Rect(20, 20, 340, 280), cajaIzq, estilo);
    GUI.Box(new Rect(375, 20, 340, 280), cajaDer, estilo);
  }
}