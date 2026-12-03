# Seminario Mundos Virtuales

Repositorio con el código correspondiente a los ejercicios del seminario.

**Versión de Unity:** 6.6

| Autores | ALU |
| :--- | :--- |
| Érika Crespo Molero | alu0101639185@ull.edu.es |
| Sonia Frías Jiménez | alu0101492513@ull.edu.es |
| Candela García Cruz | alu0101655659@ull.edu.es |
| Saúl Lorenzo Armas | alu0101642468@ull.edu.es |

<details>
  <summary><b>Índice de ejercicios</b></summary>

1. [Ejercicio 1](#ejercicio-1)
2. [Ejercicio 2](#ejercicio-2)
3. [Ejercicio 3](#ejercicio-3)
4. [Ejercicio 4](#ejercicio-4)
5. [Ejercicio 5](#ejercicio-5)
6. [Ejercicio 6](#ejercicio-6)
7. [Ejercicio 7](#ejercicio-7)
8. [Ejercicio 8](#ejercicio-8)
9. [Ejercicio 9](#ejercicio-9)
10. [Ejercicio 10](#ejercicio-10)
11. [Ejercicio 11](#ejercicio-11)
12. [Ejercicio 12](#ejercicio-12)
13. [Ejercicio 13](#ejercicio-13)
14. [Ejercicio 14](#ejercicio-14)
15. [Ejercicio 15](#ejercicio-15)
16. [Ejercicio 16](#ejercicio-16)
17. [Ejercicio 17](#ejercicio-17)
18. [Ejercicio 18](#ejercicio-18)
19. [Ejercicio 19](#ejercicio-19)

</details>

## Ejercicio 1
**¿Qué funciones y propiedades se pueden usar en los scripts de Unity para llevar a cabo traslaciones, rotaciones y escalados tanto en espacio local como en espacio global?**

---

Las transformaciones geométricas de un `GameObject` se gestionan principalmente mediante su componente `Transform`. Dependiendo de si operamos respecto al sistema de referencia local (ejes `right`, `up`, `forward` respecto a su padre) o respecto al sistema de referencia mundial/global (ejes fijos de la escena), se utilizan las siguientes propiedades y métodos:

* **Traslación:**
  * **Espacio local:** Se emplea `transform.localPosition` (posición relativa al objeto padre) o `transform.Translate(Vector3, Space.Self)` para moverlo siguiendo su propia orientación.
  * **Espacio global:** Se usa la propiedad `transform.position` para leer o fijar la posición en el mundo, o el método `transform.Translate(Vector3, Space.World)` para desplazarlo respecto a los ejes de la escena.

* **Rotación:**
  * **Espacio local:** Se recurre a `transform.localRotation` o `transform.localEulerAngles` (rotación respecto al padre), y a `transform.Rotate(Vector3, Space.Self)` para rotar sobre los propios ejes del objeto.
  * **Espacio global:** Se utilizan `transform.rotation` (cuaterniones) o `transform.eulerAngles` (grados) para fijar la orientación mundial, y `transform.Rotate(Vector3, Space.World)` para giros incrementales sobre los ejes de la escena.

* **Escalado:**
  * **Espacio local:** Se modifica directamente mediante la propiedad `transform.localScale` (escalado respecto al padre).
  * **Espacio global:** Unity dispone de `transform.lossyScale`, pero es una propiedad de **solo lectura** que devuelve la escala global acumulada de la jerarquía.

<p align="center">
  <img src="Ejercicio1/ejercicio1.jpg" alt="Transformaciones geometricas" />  
</p>

>*Nota sobre objetos con `Rigidbody`:* Si el objeto tiene un componente `Rigidbody` y participa en la simulación física, en lugar de alterar `Transform` directamente se utilizan `rb.position`, `rb.rotation`, `rb.MovePosition()`, `rb.MoveRotation()` o fuerzas (`rb.AddForce()`, `rb.AddTorque()`) para no romper las colisiones.

## Ejercicio 2
**Supón que aplicas las siguientes dos secuencias de transformaciones a un objeto en Unity  mediante script:**
* **Secuencia A: Escala el objeto al doble en el eje X (Vector3(2, 1, 1)) y posteriormente aplícale una rotación de 45º respecto al eje Z.**
* **Secuencia B: Rota el objeto 45º respecto al eje Z y posteriormente aplícale un escalado al doble en el eje X (Vector3(2, 1, 1)).**

---

Al aplicar las dos secuencias sobre un objeto:

* **Secuencia A** (cubo rojo): Primero se duplica la longitud del objeto sobre su eje X (`transform.localScale = new Vector3(2f, 1f, 1f)`) y, posteriormente, al objeto ya alargado se aplica una rotación de 45º alrededor del eje Z (`transform.Rotate(0f, 0f, 45f)`).  Como resultado, conserva su forma rectangular proporcionada, simplemente inclinada 45º.
* **Secuencia B:** Se distinguen dos comportamientos según el sistema de referencia del escalado:
  * Escalado en espacio global (escalando un objeto padre sin rotar, cubo azul): El objeto gira primero 45º y después se estira al doble respecto al eje X fijo de la escena, provocando una deformación angular (cizallamiento).
  * Escalado local directo en Unity (cubo verde): Unity reconstruye internamente la matriz de transformación siempre en el orden fijo Escala $\rightarrow$ Rotación $\rightarrow$ Traslación ($M = T \cdot R \cdot S$), por lo que `localScale` actúa sobre el eje X local antes de aplicar la rotación, , dando exactamente el mismo resultado visual que la Secuencia A (un rectángulo inclinado 45º con sus ángulos rectos intactos).
  ![alt text](Ejercicio2/ejercicio2.png)

## Ejercicio 3
**¿Obtendrías el mismo resultado en ambos casos? Justifica la respuesta geométricamente y mediante el álgebra matricial de transformaciones afines**

---

**No se obtiene el mismo resultado** en ambos casos (salvo si se escala localmente la secuencia B en Unity, donde el motor reordena las operaciones internamente). Matemáticamente, el resultado es distinto porque **las transformaciones afines no son conmutativas** cuando se combinan rotaciones y escalados no uniformes.

### 1. Justificación geométrica
- En la **Secuencia A**, el estiramiento se aplica antes de girar, alineado con los ejes naturales del objeto. Al rotarlo después 45º, la geometría gira rígidamente conservando la perpendicularidad de sus caras (un cuadrado se convierte en un rectángulo inclinado 45º).
- En la **Secuencia B** (aplicando el escalado posterior en el espacio global), el giro inicial de 45º desalinea los ejes del objeto respecto a los ejes del mundo. Al aplicar después un escalado no uniforme en el eje X global, los vértices se estiran horizontalmente según su posición en el mundo y no según la orientación del objeto, generando **cizallamiento**: los ángulos rectos se deforman y la figura pasa a ser un romboide sesgado. *(Si en Unity se emplea `transform.localScale`, se evita el cizallamiento porque el motor escala sobre los ejes locales del objeto, obteniendo el mismo resultado que en A).*

### 2. Justificación mediante álgebra matricial de transformaciones afines

En coordenadas homogéneas ($4 \times 4$), las matrices de escalado $S(2, 1, 1)$ y de rotación respecto al eje Z, $R_z(\theta)$, son:

$$
S = \begin{bmatrix} 
2 & 0 & 0 & 0 \\ 
0 & 1 & 0 & 0 \\ 
0 & 0 & 1 & 0 \\ 
0 & 0 & 0 & 1 
\end{bmatrix}
\qquad
R_z(\theta) = \begin{bmatrix} 
\cos\theta & -\sin\theta & 0 & 0 \\ 
\sin\theta & \cos\theta & 0 & 0 \\ 
0 & 0 & 1 & 0 \\ 
0 & 0 & 0 & 1 
\end{bmatrix}
$$

Al concatenar transformaciones sobre un vértice columna $v$ (multiplicando de derecha a izquierda según el orden de aplicación), el producto de matrices **no es conmutativo** ($R_z \cdot S \neq S \cdot R_z$):

**Matriz resultante de la Secuencia A** (primero *S*, después *Rz(45º)*):

$$
M_A = R_z(45^\circ) \cdot S = \begin{bmatrix} 
2\cos 45^\circ & -\sin 45^\circ & 0 & 0 \\ 
2\sin 45^\circ & \cos 45^\circ & 0 & 0 \\ 
0 & 0 & 1 & 0 \\ 
0 & 0 & 0 & 1 
\end{bmatrix}
$$

El factor de escala $2$ multiplica a la **primera columna** (escala el eje local X antes de rotar).

**Matriz resultante de la Secuencia B en espacio global** (primero *Rz(45º)*, después *S*):

$$
M_B = S \cdot R_z(45^\circ) = \begin{bmatrix} 
2\cos 45^\circ & -2\sin 45^\circ & 0 & 0 \\ 
\sin 45^\circ & \cos 45^\circ & 0 & 0 \\ 
0 & 0 & 1 & 0 \\ 
0 & 0 & 0 & 1 
\end{bmatrix}
$$

El factor de escala $2$ multiplica a la **primera fila** (escala la coordenada X global tras haber aplicado la rotación).

Dado que $M_A \neq M_B$ (al ser $S$ un escalado no uniforme, $$R_z(45^\circ) \cdot S \neq S \cdot R_z(45^\circ)$$
), la transformación resultante $v' = M \cdot v$ es distinta en cada secuencia.

## Ejercicio 4
** **Dado un objeto con Position (2, 0, -5) y Rotation (0, 90, 0) en el Inspector, ¿cómo puedes calcular mediante código las coordenadas globales de un punto definido en su espacio local como *P_local* = (1, 1, 1)? Indica la función específica de Unity que realiza esta operación.**

---

Para convertir un punto definido en el espacio local de un objeto al sistema de coordenadas global (mundial) en Unity, se utiliza la función específica **`transform.TransformPoint(Vector3 position)`** del componente `Transform`. Este método aplica automáticamente la escala, rotación y traslación del objeto sobre el punto dado (equivalente a multiplicarlo por su matriz de modelo $M$).

**Código en C#:**
```csharp
void Start() {
    Vector3 localPoint = new Vector3(1f, 1f, 1f);
    Vector3 globalPoint = transform.TransformPoint(localPoint);

    Debug.Log("Punto local:" + localPoint);
    Debug.Log("Punto en espacio global: " + globalPoint); // Resultado: (3.0, 1.0, -6.0)
}
```

**Cálculo del resultado:**

Partiendo de `Position (2, 0, -5)` y `Rotation (0, 90, 0)`:

1. **Rotación:** Al girar 90° alrededor del eje Y, el eje Z local pasa a apuntar hacia $+X$ global y el eje X local pasa a apuntar hacia $-Z$ global, convirtiendo $(1, 1, 1)$ en $(1, 1, -1)$.
2. **Traslación:** Al sumar la posición del objeto $(2, 0, -5)$, las coordenadas globales resultantes son **`(3, 1, -6)`**.

![gif](Ejercicio4/ejercicio4.gif)

## Ejercicio 5
Sitúa una esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista (frustum) de modo que quede recortada parcialmente por el plano de corte cercano (Near Clip Plane).
Para esto ponemos una esfera a escala 2, ya que por defecto el diámetro mide 1, y de esta forma conseguimos que el radio mida 1, colocamos la cámara por ejemplo en (0,0,0) y la esfera en (0,0,5). La esfera ocupa en profundidad el intervalo `[d - radio, d + radio]`, donde d es la distancia del centro de la esfera a la cámara medida a lo largo del eje de la cámara.
Según dónde esté el near plane:

| Valor de near | Resultado |
| ------------- | --------- |
| near < d - r | La esfera se ve entera |
| d - r < near < d + r | Recorte parcial |
| near > d + r | Esfera totalmente fuera |

En el código lo hacemos de esta forma para que la esfera quede recortada parcialmente y vemos como resultado un anillo:

```csharp
float d = Vector3.Dot(esfera.position - transform.position, transform.forward);
cam.nearClipPlane = d - radio * 0.5f;   
cam.farClipPlane  = d + 100f;
```

Vector3.Dot(..., transform.forward) proyecta el vector cámara→esfera sobre el eje de la cámara. Así d es la profundidad real, y funciona aunque la cámara esté rotada.
nearClipPlane es la propiedad que fija el plano cercano.
El far plane se mantiene siempre mayor que el near, para que el frustum sea válido.

![gif](Ejercicio5/ejercicio5.gif)

## Ejercicio 6
Sitúa la esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista para que quede completamente fuera de la vista por estar por delante del plano cercano.
Es el mismo montaje que el ejercicio anterior, pero con el plano cercano más lejos que toda la esfera. Así la esfera queda entre la cámara y el near plane y se descarta entera. El código quedaría así:

```csharp
Camera cam = GetComponent<Camera>();
float d = Vector3.Dot(esfera.position - transform.position, transform.forward);
float radio = 1f;
cam.nearClipPlane = d + radio + 0.5f;  
cam.farClipPlane  = cam.nearClipPlane + 100f;
```

![gif](Ejercicio6/ejercicio6.gif)

## Ejercicio 7
¿Cómo puedes modificar por código el ángulo de visión de la cámara en proyección en perspectiva? ¿Qué efecto visual produce disminuir significativamente dicho ángulo compensándolo con el alejamiento físico de la cámara respecto al Objeto (efecto Dolly Zoom)?
Por código podemos modificar el ángulo de visión de la siguiente manera:
```csharp
Camera.main.fieldOfView = 30f;
```
También se puede hacer con cam.focalLength si cam.usePhysicalProperties = true.

![gif](Ejercicio7/ejercicio7_fov.gif)

El efecto visual de reducir mucho el FOV equivale a un teleobjetivo. El objeto se ve más grande, la perspectiva se aplana (menos convergencia de líneas) y la profundidad se comprime, lo que hace que fondo y primer plano parecen más cercanos entre sí.

![gif](Ejercicio7/ejercicio7_fov_reducido.gif)

En cambio en el Dolly Zoom (efecto Vértigo) se reduce el FOV mientras se aleja la cámara para que el sujeto mantenga el mismo tamaño en pantalla. El sujeto no cambia, pero el fondo se "agranda" y se acerca, y la perspectiva se aplana. Da una sensación de distorsión del espacio.
La relación que mantiene constante el tamaño del sujeto (ancho w) es:
$d = w / (2 · tan(FOV/2))$

![gif](Ejercicio7/ejercicio7_dolly_zoom.gif)

## Ejercicio 8
Es correcta la siguiente afirmación: "Para realizar la proyección al espacio 2D, en el inspector de la cámara, cambiaremos el valor de projection, asignándole el valor de orthographic". Indicar cómo se realiza esta misma operación desde un script en C#. 
Es cierto que en el Inspector, en el componente Camera, se cambia Projection de Perspective a Orthographic, es la forma de obtener la proyección típica de juegos 2D. Sin embargo, la proyección a "espacio 2D" no es exclusiva de la ortográfica. Toda proyección (también la perspectiva) transforma el mundo 3D en una imagen 2D de pantalla. La ortográfica es una proyección paralela, no hay reducción de tamaño con la distancia. Al cambiar a ortográfica, el parámetro FOV deja de usarse y pasa a controlar la vista Size (orthographicSize, la mitad de la altura visible).
Con script lo haríamos así:

```csharp
Camera cam = Camera.main;
cam.orthographic = true;       
cam.orthographicSize = 5f;
```

En el script no existe una propiedad "projection" con valor "orthographic", sino el booleano orthographic.

![gif](Ejercicio8/ejercicio8.gif)


## Ejercicio 9
**Especifica cómo realizar las siguientes operaciones de rotación utilizando exclusivamente la estructura `Quaternion` (evitando `Transform.Rotate` o el uso de ángulos de Euler directos):**
- **Una rotación de 60º alrededor del eje Y global.**
- **Orientar el eje frontal de un objeto hacia un punto objetivo en el espacio.**
- **Una interpolación esférica suave entre dos orientaciones.**

---

Para operar con cuaterniones de forma directa y evitar problemas como el bloqueo de cardán (*gimbal lock*), Unity proporciona métodos estáticos y operadores dentro de la estructura `Quaternion`:

1. **Rotación de 60º alrededor del eje Y global** (cubo verde):
   Se utiliza **`Quaternion.AngleAxis(float angle, Vector3 axis)`** pasando el ángulo y el eje mundial `Vector3.up` (igual a hacer `new Vector3(0f, 1f, 0f)`). Para aplicarla sobre la orientación actual respecto al espacio global, se multiplica el cuaternión de rotación por la izquierda (`rotacionY * transform.rotation`):
   ```csharp
   Quaternion rotationY = Quaternion.AngleAxis(60f, Vector3.up);
   transform.rotation = rotationY * transform.rotation; // Aplica el giro en espacio global
   ```
2. **Orientar el eje frontal (`+Z`) de un objeto hacia un punto objetivo** (cubo azul):
Se utiliza **`Quaternion.LookRotation(Vector3 forward, Vector3 upwards)`**, pasándole el vector dirección normalizado (o directo) desde la posición del objeto hasta el punto objetivo (`puntoObjetivo - transform.position`) en el ejemplo el objetivo es la esfera azul:
```csharp
Vector3 direction = puntoObjetivo - transform.position;
transform.rotation = Quaternion.LookRotation(direction);
```
3. **Interpolación esférica suave entre dos orientaciones** (cubo rojo):
Se utiliza **`Quaternion.Slerp(Quaternion a, Quaternion b, float t)`** (*Spherical Linear Interpolation*), que interpola a velocidad angular constante entre una rotación inicial `rotacionA` y una final `rotacionB` según un factor `t` comprendido entre `0` y `1`:
```csharp
transform.rotation = Quaternion.Slerp(rotationA, rotationB, t);
```
> **Nota visual:** Cada cubo incorpora una pequeña esfera azul oscuro en su cara frontal (`+Z`) que actúa como marcador de orientación, permitiendo distinguir visualmente hacia dónde apunta el frente de cada objeto tras aplicar su respectiva rotación.

![gif](Ejercicio9/ejercicio9.gif)

## Ejercicio 10
**¿Cómo puedes averiguar la matriz de proyección en perspectiva que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?**

---

Para obtener la matriz de proyección en perspectiva desde un script en Unity, la cámara debe estar en modo perspectiva (`cam.orthographic == false`) y se accede a su propiedad `projectionMatrix`:

```csharp
Matrix4x4 proj = cam.projectionMatrix;
```

Esta matriz $4 \times 4$ se encarga de pasar los puntos desde el espacio de cámara (*View Space*) al espacio de recorte (*Clip Space*). Sus valores dependen de los parámetros de la cámara: el `fieldOfView` (ángulo de apertura: cuanto mayor es, más escena abarca pero más pequeños se ven los objetos), el `aspect` (relación entre el ancho y el alto de la pantalla), el `nearClipPlane` (plano cercano) y el `farClipPlane` (plano lejano).

En esta matriz, la última fila es siempre `(0, 0, -1, 0)`. Esto es porque ese `-1` coge la profundidad negativa de la cámara, la pasa a positivo y la guarda en la componente `w`. Así, cuando luego se dividen las coordenadas (x,y,z) entre `w`, los objetos más lejanos se dividen entre un número más grande y se dibujan más pequeños en pantalla.

<p align="center">
  <img src="Ejercicio10/Ejercicio10.gif" alt="Proyección en perspectiva" />
</p>

## Ejercicio 11
**¿Cómo puedes averiguar la matriz de proyección ortográfica que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?**

---

Para conseguir la matriz de proyección ortográfica se utiliza la misma propiedad `cam.projectionMatrix`, pero asegurándonos de que la cámara tenga activado el modo ortográfico (`cam.orthographic = true`):

```csharp
cam.orthographic = true;
Matrix4x4 orthoProj = cam.projectionMatrix;
```

En este caso, en lugar del `fieldOfView`, el tamaño del área visible se controla con `orthographicSize` (además del `aspect` y los planos cercano y lejano). A diferencia de la perspectiva, su última fila es siempre `(0, 0, 0, 1)`. Esto es porque al mantener `w = 1`, las coordenadas no se encogen según la distancia y todos los objetos conservan el mismo tamaño en pantalla estén cerca o lejos.

<p align="center">
  <img src="Ejercicio11/Ejercicio11.gif" alt="Proyección ortográfica" />
</p>

---

Tanto para el modo en perspectiva como para el ortográfico, si queremos asegurarnos de leer exactamente la matriz usada en el **último frame renderizado**, hay que tener en cuenta dos detalles:

- **Cuándo leerla según el Render Pipeline:** En proyectos con **URP o HDRP** (lo habitual en Unity 6), se captura suscribiéndose al evento `RenderPipelineManager.endCameraRendering` y comprobando que la cámara que ha terminado de renderizar es la nuestra. En proyectos con el **Built-in Render Pipeline**, basta con leerla dentro del método `OnPostRender()`.
- **Matriz de cámara frente a matriz de GPU:** `cam.projectionMatrix` devuelve la matriz estándar de la cámara (en formato OpenGL). Si se necesita la matriz exacta adaptada a la tarjeta gráfica (DirectX, Vulkan o Metal), se utiliza `GL.GetGPUProjectionMatrix(cam.projectionMatrix, false)`.

Además, es importante leer la matriz correspondiente al último frame renderizado por dos motivos:

- **Puede cambiar de un frame a otro:** si el jugador hace zoom, si se redimensiona la ventana del juego o si se cambia entre perspectiva y ortográfica en medio de la partida, la matriz de proyección cambia.
- **Puede cambiar dentro del mismo frame:** todos los scripts ejecutan su `Update()` uno detrás de otro. Si se lee `cam.projectionMatrix` en `Update()`, puede que otro script (por ejemplo, uno que hace zoom al apuntar) modifique la cámara justo después en ese mismo frame antes de dibujar la imagen. Al leerla tras terminar el renderizado (`endCameraRendering` o `OnPostRender()`), se garantiza obtener los valores exactos que se acaban de usar para pintar la pantalla.

## Ejercicio 12
**¿Cómo puedes obtener la matriz de transformación entre el sistema de coordenadas local de un objeto y el sistema mundial (World)?**

---

Para obtener la matriz que pasa un punto del sistema de coordenadas local de un objeto al sistema mundial (la matriz de modelo $M$), se accede a la propiedad `localToWorldMatrix` de su componente `Transform`:

```csharp
Matrix4x4 modelMatrix = transform.localToWorldMatrix;
```

Esta matriz $4 \times 4$ es de solo lectura y Unity la calcula automáticamente combinando la traslación, rotación y escala del objeto ($M = T \cdot R \cdot S$). Además, si el objeto es hijo de otro en la jerarquía de la escena, Unity ya tiene en cuenta las transformaciones de todos sus padres para devolver la conversión directa al espacio mundial.

En la matriz resultante, la cuarta columna indica la posición del objeto en el mundo, mientras que el bloque superior izquierdo de $3 \times 3$ recoge su rotación y su escala. Si en algún momento se necesitase hacer el paso contrario (de mundo a local), Unity dispone de la propiedad inversa `transform.worldToLocalMatrix`.

<p align="center">
  <img src="Ejercicio12/Ejercicio12.gif" alt="Matriz localToWorldMatrix" />
</p>

Para apreciar mejor los cambios  en cada columna y fila, en el siguiente GIF se muestra la matriz mientras se modifican la posición, la rotación y la escala del cubo:

<p align="center">
  <img src="Ejercicio12/Ejercicio12_tabla.gif" alt="Detalle ampliado de localToWorldMatrix" />
</p>

## Ejercicio 13
¿Cómo puedes obtener la matriz para cambiar al sistema de referencia de vista (CameraNiew space)? ¿Por qué los valores del eje Z cambian de signo en este espacio respecto al espacio mundial?
La matriz se obtiene de esta forma:

```csharp
Matrix4x4 V = Camera.main.worldToCameraMatrix;
```

Lo cual equivale a esto:
```csharp
Matrix4x4 V = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Camera.main.transform.worldToLocalMatrix;
```

Es decir, es la inversa de la transformación de la cámara (worldToLocalMatrix, que lleva de mundo a local de la cámara) con la Z invertida. Cambia el signo del eje Z porque el espacio mundial de Unity (y el local de los objetos) es de mano izquierda, con la cámara mirando hacia +Z y el espacio de vista usa la convención de OpenGL, de mano derecha, donde la cámara mira hacia -Z. Por eso worldToCameraMatrix incluye el escalado (1, 1, -1), por tanto un objeto situado delante de la cámara tiene Z negativa en el espacio de vista, aunque en el mundo esté en +Z respecto a ella. Por ejemplo si tenemos la cámara en el origen y un objeto en el mundo en (0, 0, 5), en el espacio de vista el objeto estará en (0, 0, -5).
Matriz cámara obtenida con código anterior:

![imagen](Ejercicio13/ejercicio13.png)

## Ejercicio 14
**Escribe un script en Unity que calcule la matriz completa de transformación modelo-vista-proyección ($M \cdot V \cdot P$) para un objeto determinado en la escena y la muestre por consola.**

---

Para calcular la matriz completa MVP (que permite pasar directamente un vértice desde el espacio local del objeto al espacio de recorte en una sola operación), se obtienen las tres matrices del pipeline desde la API de Unity:

- **Matriz de Modelo ($M$):** `objetoObjetivo.localToWorldMatrix`, que pasa del espacio local al mundial.
- **Matriz de Vista ($V$):** `camara.worldToCameraMatrix`, que pasa del espacio mundial al de la cámara.
- **Matriz de Proyección ($P$):** `camara.projectionMatrix`, que proyecta al espacio de recorte (*Clip Space*).

Aunque las transformaciones se aplican en orden Modelo, Vista y Proyección, en Unity se trabaja con vectores columna, por lo que las matrices se multiplican de derecha a izquierda:

```csharp
Matrix4x4 mvp = projection * view * model;
```

De esta forma, al multiplicar la matriz resultante por un punto local, primero se aplica $M$, después $V$ y por último $P$.

<p align="center">
  <img src="Ejercicio14/Ejercicio14.gif" alt="Matriz MVP en consola" />
</p>

Se pueden observar los valores obtenidos para `Cubo1` en las siguientes tablas :

<p align="center">
  <img src="Ejercicio14/Tabla1_14.png" alt="Matrices Model y View de Cubo1" width="45%" />
  <img src="Ejercicio14/Tabla2_14.png" alt="Matrices Projection y MVP de Cubo1" width="45%" />
</p>

## Ejercicio 15
**Aplica una rotación en el Start de uno de los objetos de la escena y muestra en la consola o pantalla la matriz de cambio al sistema de referencias mundial resultante.**

---

Para este ejercicio se ha añadido el script [RotacionStart.cs](Ejercicio15/RotacionStart.cs) a `Cubo1`. Dentro de `Start()`, primero se guarda la matriz `transform.localToWorldMatrix` inicial para poder compararla, luego se aplica una rotación de $45^\circ$ en el eje Y mediante `transform.Rotate()` y, por último, se vuelve a leer la matriz resultante:

```csharp
transform.Rotate(AngulosRotacion);
_matrizDespues = transform.localToWorldMatrix;
```

Los resultados se muestran tanto por consola (`Debug.Log`) como en pantalla mediante `OnGUI`. Al comparar ambas matrices se observa que la cuarta columna (la posición del objeto) no cambia al no haber desplazamiento, mientras que la submatriz superior izquierda de $3 \times 3$ pasa de la matriz identidad a la matriz de rotación sobre el eje Y ($R_y(45^\circ)$), con los valores $\cos(45^\circ) \approx 0.707$ y $\pm\sin(45^\circ) \approx \pm 0.707$ en las filas y columnas de $X$ y $Z$.

<p align="center">
  <img src="Ejercicio15/Ejercicio15.gif" alt="Matriz localToWorldMatrix tras rotación en Start" />
</p>

Se pueden observar los valores obtenidos para `Cubo1` en las siguientes tablas :

<p align="center">
  <img src="Ejercicio15/Ejercicio15_Tabla1.png" alt="Matrices Model y View de Cubo1" width="45%" />
  <img src="Ejercicio15/Ejercicio15_Tabla2.png" alt="Matrices Projection y MVP de Cubo1" width="45%" />
</p>

## Ejercicio 16
**Explicita la matriz de transformación de modelo (M) 4x4 correspondiente a un Objeto cuyo Transform en el Inspector indica: Position (3, 1, 1), Rotation (0, 0, 0) y Scale (2, 2, 2). Realiza la multiplicación matricial sobre el punto local P = (0.5, 0.5, 0.5) para obtener sus coordenadas en el espacio del mundo**.

---

La matriz de transformación de modelo se obtiene calculando el producto de matrices $M = T \cdot R \cdot S$, donde:
- T es la matriz de traslación
- R la matriz de rotación que se calcula como el producto de las matrices individuales en los 3 ejes de rotación:  $R = R_y \cdot R_x \cdot R_z$ 
- S es la matriz de escala

Además, dado que el objeto para el que se quieren obtener las coordenadas no está girado en ningún eje, en ese caso concreto R es la matriz identidad $I_{4x4}$.

$$M = \underbrace{\begin{pmatrix} 1 & 0 & 0 & 3 \\\\ 0 & 1 & 0 & 1 \\\\ 0 & 0 & 1 & 1 \\\\ 0 & 0 & 0 & 1 \end{pmatrix}}_{T} \cdot \underbrace{\begin{pmatrix} 1 & 0 & 0 & 0 \\\\ 0 & 1 & 0 & 0 \\\\ 0 & 0 & 1 & 0 \\\\ 0 & 0 & 0 & 1 \end{pmatrix}}_{R = I} \cdot \underbrace{\begin{pmatrix} 2 & 0 & 0 & 0 \\\\ 0 & 2 & 0 & 0 \\\\ 0 & 0 & 2 & 0 \\\\ 0 & 0 & 0 & 1 \end{pmatrix}}_{S} = \begin{pmatrix} 2 & 0 & 0 & 3 \\\\ 0 & 2 & 0 & 1 \\\\ 0 & 0 & 2 & 1 \\\\ 0 & 0 & 0 & 1 \end{pmatrix}$$

Para obtener las coordenadas de un punto en el espacio mundial, se debe multiplicar M por el punto P. Al trabajar en coordenadas homogéneas, el punto está expresado en sus 3 coordenadas espaciales y una cuarta componente w añadida, cuyo valor tomará 1 si es un punto o 0 si es una dirección. Por tanto, el resultado para el punto (0.5, 0.5, 0.5) es:

$$P_{\text{mundo}} = M \cdot P_{\text{local}} = \begin{pmatrix} 2 & 0 & 0 & 3 \\\\ 0 & 2 & 0 & 1 \\\\ 0 & 0 & 2 & 1 \\\\ 0 & 0 & 0 & 1 \end{pmatrix} \cdot \begin{pmatrix} 0.5 \\\\ 0.5 \\\\ 0.5 \\\\ 1 \end{pmatrix} = \begin{pmatrix} (2 \cdot 0.5) + (0 \cdot 0.5) + (0 \cdot 0.5) + (3 \cdot 1) \\\\ (0 \cdot 0.5) + (2 \cdot 0.5) + (0 \cdot 0.5) + (1 \cdot 1) \\\\ (0 \cdot 0.5) + (0 \cdot 0.5) + (2 \cdot 0.5) + (1 \cdot 1) \\\\ (0 \cdot 0.5) + (0 \cdot 0.5) + (0 \cdot 0.5) + (1 \cdot 1) \end{pmatrix} = \begin{pmatrix} 4 \\\\ 2 \\\\ 2 \\\\ 1 \end{pmatrix}$$

## Ejercicio 17
**Crea una escena en Unity con los siguientes elementos: cámara principal, plano base (como suelo) y tres cubos de distinto color (rojo, verde, azul) colocados en posiciones distintas en el espacio. Realiza un script de depuración adjunto a la cámara que permita visualizar en consola o en pantalla las matrices de transformación (Model, View, Projection) y sus resultados aplicados sobre un vértice de cada cubo.**

---

Se ha creado la escena incluyendo la cámara, plano y los cubos, colocados en posiciones arbitrarias. 

![imagen](Ejercicio17/ejercicio17.png)

El [script](Ejercicio17/VisualizacionMatriz.cs) contiene las referencias a los 3 objetos y muestra por pantalla utilizando OnGUI las matrices de proyección (projectionMatrix) y vista (worldToCameraMatrix), obtenidas a través de la cámara. Luego, para cada objeto se obtiene la matriz modelo a través de localToWorldMatrix, aunque se podría calcular a mano siguiendo los pasos descritos en el ejercicio anterior, y se calculan para un vértice los resultados de aplicar las transformaciones sucesivas (de espacio local a mundo, cámara, espcio de recorte, viewport y pixeles de la pantalla).

Además, muestra mediante gizmos el vértice **(-0.5, 0.5, -0.5)** de cada cubo.

## Ejercicio 18
**Dibuja en un programa de edición gráfica o diagrama el recorrido de las coordenadas de un vértice específico del cubo rojo a lo largo del pipeline gráfico:** 

    Local → World → Camera/View → Clip Space → NDC → Viewport/Screen\

**Indica cómo cambia su valor en cada espacio y aplica la transformación manualmente a un punto (por ejemplo, el vértice (0.5, 0.5, 0.5)) registrando los resultados paso a paso.**

---

Para el punto (-0.5, 0.5, -0.5) del cubo rojo el script del ejercicio anterior obtuvo los siguientes resultados: ![imagen](Ejercicio18/Ejercicio18.png)

Aplicando las operaciones manualmente se obtienen resultados muy parecidos, las diferencias se deben a la aproximación de los valores.

![diagrama](Ejercicio18/PipelineCoordenadasClaro.png)

## Ejercicio 19
**En la escena del ejercicio 17, mueve o rota uno de los cubos y muestra cómo cambian los valores de su matriz de modelo. Rota la cámara y muestra cómo se modifica la matriz de vista. Cambia entre proyección ortográfica y perspectiva en tiempo de ejecución y compara las diferencias numéricas de los elementos de la matriz de proyección.**

---

### Traslación y rotación de un cubo

En el vídeo se puede observar cómo, al mover o rotar el cubo, cambia la matriz $M = T \cdot R \cdot S$ y el resultado del punto $P$. 

![gif](Ejercicio19/MovimientoRotacionCubo.gif)

En la primera parte del vídeo se mueve el cubo en sus componentes $(x, y, z)$ de manera independiente, lo que permite observar cómo influyen en la matriz $M$. Dado que se modifica únicamente la matriz de traslación $T$, cuya forma es:

![alt text](Ejercicio19/image.png)

Los cambios se ven reflejados en la cuarta columna y en la fila correspondiente a la componente concreta que se modifica; es decir, al variar la posición en $x$, cambia el primer valor de la cuarta columna en la matriz $M$, desplazando directamente las coordenadas globales del vértice $P$.

En la segunda parte, al rotar el cubo cambia la matriz ya que se está modificando la matriz de rotación $R$, que se calcula como $R = R_y \cdot R_x \cdot R_z$. 

![alt text](Ejercicio19/image-1.png) ![alt text](Ejercicio19/image-2.png) ![alt text](Ejercicio19/image-3.png)

Para observar adecuadamente cómo afecta cada una de estas tres matrices, en el vídeo se gira una componente manteniendo las otras dos a $0$. Por ejemplo, al girar únicamente sobre el eje $x$, vemos cómo los valores que cambian en la submatriz superior izquierda de $3 \times 3$ coinciden exactamente con los de la matriz $R_x$ (imagen *Rotation X*), y ocurre de forma análoga al rotar individualmente sobre los ejes $y$ y $z$. Al mismo tiempo, esta rotación desplaza el vértice $P$ alrededor del centro del cubo en el espacio del mundo.

### Traslación y rotación de la cámara

En este caso se mueve la cámara, lo que afecta a la matriz $V$ y cambia el resultado del punto $P$ (a partir del paso Camera/View del pipeline).

![gif](Ejercicio19/RotacionCamara.gif)

En el caso del movimiento, los cambios también se reflejan en la cuarta columna de $V$, aunque con signo inverso en $𝑋$ e $𝑌$ respecto al cubo. Por otra parte, al rotar la cámara los valores no coinciden directamente con las matrices $𝑅_𝑥, 𝑅_𝑦, 𝑅_𝑧$ ya que la matriz de vista aplica la rotación inversa y sigue la convención de que el espacio de cámara mira hacia $-Z$ invirtiendo el signo de la tercera fila.

### Proyección Ortográfica y perspectiva

Al cambiar la proyección de perspectiva a ortográfica se observan cambios sobre la matriz de proyección y cambia el resultado del punto $P$ (a partir del paso Clip Space del pipeline).

![gif](Ejercicio19/Proyeccion.gif)

El cambio de perspectiva en este caso afecta a toda la matriz ya que se construyen de manera diferente según el tipo. En el caso de la **perspectiva** se transforma utiliza un tronco de pirámide (frustum) y en el caso de la **ortográfica** una caja rectangular.

![perspectiva](Ejercicio19/image-perspectiva.png) ![ortografica](Ejercicio19/image-ortografica.png)

Visualmente, en **perspectiva** la cuarta fila copia la profundidad en la componente homogénea ($w = -z_{\text{view}}$), de modo que al realizar la división perspectiva en *NDC* los objetos más lejanos se proyectan más pequeños. En cambio, en proyección **ortográfica** la cuarta fila mantiene $w = 1$, eliminando la deformación por profundidad y haciendo que los cubos conserven el mismo tamaño en pantalla independientemente de su distancia a la cámara.
