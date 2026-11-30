using UnityEngine;
using UnityEngine.Rendering;

public class MostrarProyeccion : MonoBehaviour {
  private Camera _cam;
  private Matrix4x4 _matrizCamara;
  private Matrix4x4 _matrizGpu;

  private void Awake() {
    _cam = GetComponent<Camera>();
  }

  private void Start() {
    CapturarMatrices();
  }

  private void OnEnable() {
    // Forma de hacerlo si el proyecto usa URP / HDRP (el estándar en Unity 6).
    RenderPipelineManager.endCameraRendering += AlTerminarRender;
  }

  private void OnDisable() {
    RenderPipelineManager.endCameraRendering -= AlTerminarRender;
  }

  private void AlTerminarRender(ScriptableRenderContext context, Camera camaraRenderizada) {
    if (camaraRenderizada == _cam) {
      CapturarMatrices();
    }
  }

  // Forma de hacerlo si el proyecto usa Built-in Render Pipeline.
  private void OnPostRender() {
    CapturarMatrices();
  }

  // Forma de capturar las matrices de proyección en formato de la cámara y de la GPU.
  private void CapturarMatrices() {
    _matrizCamara = _cam.projectionMatrix;
    _matrizGpu = GL.GetGPUProjectionMatrix(_cam.projectionMatrix, false);
  }

  private void OnGUI() {
    GUIStyle estilo = new GUIStyle(GUI.skin.box);
    estilo.fontSize = 16;
    estilo.alignment = TextAnchor.UpperLeft;
    estilo.normal.textColor = Color.white;

    string modo = _cam.orthographic ? "ORTOGRÁFICA (Ej. 11)" : "PERSPECTIVA (Ej. 10)";
    string texto = $"Modo: {modo}\n\n" +
                   $"cam.projectionMatrix:\n{_matrizCamara.ToString("F3")}\n" +
                   $"GL.GetGPUProjectionMatrix:\n{_matrizGpu.ToString("F3")}";

    GUI.Box(new Rect(20, 20, 420, 310), texto, estilo);

    // Botón en pantalla para cambiar de modo 
    if (GUI.Button(new Rect(20, 340, 260, 35), "Cambiar Perspectiva / Ortográfica")) {
      _cam.orthographic = !_cam.orthographic;
    }
  }
}
