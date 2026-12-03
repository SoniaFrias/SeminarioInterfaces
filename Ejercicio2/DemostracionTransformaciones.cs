using UnityEngine;

public class DemostracionTransformaciones : MonoBehaviour
{
  public enum ModoPrueba
  {
    SecuenciaA_EscalarLuegoRotar,
    SecuenciaB_RotarLuegoEscalarLocal,
    SecuenciaB_RotarLuegoEscalarGlobalConPadre
  }

  public ModoPrueba modo = ModoPrueba.SecuenciaA_EscalarLuegoRotar;

  void Start()
  {
    switch (modo)
    {
      case ModoPrueba.SecuenciaA_EscalarLuegoRotar:
        transform.localScale = new Vector3(2f, 1f, 1f);
        transform.Rotate(0f, 0f, 45f);
        break;
      case ModoPrueba.SecuenciaB_RotarLuegoEscalarLocal:
        transform.Rotate(0f, 0f, 45f);
        transform.localScale = new Vector3(2f, 1f, 1f);
        break;
      case ModoPrueba.SecuenciaB_RotarLuegoEscalarGlobalConPadre:
        transform.Rotate(0f, 0f, 45f);
        // 2. Creamos un objeto padre en el origen sin rotación
        GameObject contenedorPadre = new GameObject("PadreEscaladorGlobal");
        contenedorPadre.transform.position = Vector3.zero;
        contenedorPadre.transform.rotation = Quaternion.identity;
        // Hacemos que nuestro objeto sea hijo del padre
        transform.SetParent(contenedorPadre.transform, true);
        // 3. Escalamos al padre al doble en el eje X global de la escena
        contenedorPadre.transform.localScale = new Vector3(2f, 1f, 1f);
        Debug.Log("Secuencia B (Padre/Global) aplicada: El objeto sufre deformación por cizallamiento (shear).");
        break;
    }
  }
}