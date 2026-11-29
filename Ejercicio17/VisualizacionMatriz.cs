using UnityEngine;

public class VisualizacionMatrices : MonoBehaviour
{
    public GameObject red;
    public GameObject green;
    public GameObject blue;

    private Camera camera;

    void Start()
    {
        // Obtiene el componente cámara
        camera = GetComponent<Camera>();
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 11;

        if (camera != null) {
            Matrix4x4 view = camera.worldToCameraMatrix;
            Matrix4x4 projection = camera.projectionMatrix;
            float x = 10f;
            float y = 10f;
            GUI.Label(new Rect(x, y, 1000, 80), "Proyección Cámara");
            GUI.Label(new Rect(x, y + 20, 1000, 80), projection.ToString());
            GUI.Label(new Rect(x, y + 90, 1000, 80), "Vista Cámara");
            GUI.Label(new Rect(x, y + 110, 1000, 80), view.ToString());

            printCubeInfo(red, x, y + 180, view, projection);
            printCubeInfo(green, Screen.width - 250, y, view, projection);
            printCubeInfo(blue, Screen.width - 250, y + 200, view, projection);
        }
    }

    /* Muestra la matriz modelo de un Objeto en la GUI y transforma uno de sus vértices
     * paso a paso siguiendo el pipeline: Local-->Global-->Cámara-->Proyección   
     */
    void printCubeInfo(GameObject cube, float x, float y, Matrix4x4 view, Matrix4x4 projection) 
    {
        Matrix4x4 model = cube.transform.localToWorldMatrix;
        GUI.Label(new Rect(x, y, 1000, 80), $"Modelo {cube.name}");
        GUI.Label(new Rect(x, y + 18, 1000, 80), model.ToString());
        
        Vector3 v3 = cube.GetComponent<MeshFilter>().sharedMesh.vertices[5];
        Vector4 vLocal = new Vector4(v3.x, v3.y, v3.z, 1f);
        Vector4 vWorld = model * vLocal;
        Vector4 vView  = view * vWorld;
        Vector4 vClip  = projection * vView;
        Vector3 vNdc = new Vector3(vClip.x / vClip.w, vClip.y / vClip.w, vClip.z / vClip.w);
        Vector2 vViewport = new Vector2((vNdc.x + 1f) * 0.5f, (vNdc.y + 1f) * 0.5f);
        //Mapeo a Screen / Píxeles (rango [0, Screen.width/height])
        Vector2 vScreen = new Vector2(vViewport.x * Screen.width, vViewport.y * Screen.height);

        GUI.Label(new Rect(x, y + 82, 1000, 25), $"Vertice local {v3}");
        GUI.Label(new Rect(x, y + 98, 1000, 25), $"Vertice en mundo {vWorld}");
        GUI.Label(new Rect(x, y + 114, 1000, 25), $"Vertice en la cámara {vView}");
        GUI.Label(new Rect(x, y + 130, 1000, 25), $"Vertice en la proyección {vClip}");
        GUI.Label(new Rect(x, y + 146, 1000, 25), $"Vertice NDC {vNdc}");
        GUI.Label(new Rect(x, y + 162, 1000, 25), $"Vertice en el viewport {vViewport}");
        GUI.Label(new Rect(x, y + 178, 1000, 25), $"Vertice en pixeles {vScreen}");
    }

    // Muestra el vértice (-0.5, 0.5, -0.5) en los cubos
    void OnDrawGizmos()
    {
        Vector3 vLocal = new Vector3(-0.5f, 0.5f, -0.5f);
        Vector3 vWorldR = red.transform.localToWorldMatrix.MultiplyPoint3x4(vLocal);
        Vector3 vWorldB = blue.transform.localToWorldMatrix.MultiplyPoint3x4(vLocal);
        Vector3 vWorldG = green.transform.localToWorldMatrix.MultiplyPoint3x4(vLocal);
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(vWorldR, 0.08f);
        Gizmos.DrawSphere(vWorldB, 0.08f);
        Gizmos.DrawSphere(vWorldG, 0.08f);
    }
}