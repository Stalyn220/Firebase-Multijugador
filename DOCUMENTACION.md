# Documentación del proyecto — Clase 1: 3D

Documento técnico que describe **todo lo que tiene el juego hasta este punto**: el motor y su configuración, el mapa (terreno, texturas y relieve), la iluminación, el personaje y sus animaciones, la cámara y el código que mueve y anima al personaje.

> **Fuente de los datos:** todo lo que aparece aquí se obtuvo leyendo los archivos guardados del proyecto (escena, terreno, Animator, archivos `.meta` y scripts). Si hiciste cambios en Unity y **no los guardaste** (Ctrl + S y *File → Save Project*), no aparecen en este documento.

---

## Índice

1. [Datos generales del proyecto](#1-datos-generales-del-proyecto)
2. [Estructura de carpetas](#2-estructura-de-carpetas)
3. [La escena](#3-la-escena-samplescene)
4. [El mapa (Terrain)](#4-el-mapa-terrain)
5. [Iluminación y post-procesado](#5-iluminación-y-post-procesado)
6. [El personaje](#6-el-personaje)
7. [Animaciones](#7-animaciones)
8. [La cámara](#8-la-cámara)
9. [Explicación del código](#9-explicación-del-código)
10. [Cómo funciona todo junto](#10-cómo-funciona-todo-junto)
11. [Controles](#11-controles)
12. [Pendientes y observaciones](#12-pendientes-y-observaciones)

---

## 1. Datos generales del proyecto

| Elemento | Valor |
|---|---|
| Motor | **Unity 6** — versión `6000.6.4f1` |
| Pipeline de render | **URP** (Universal Render Pipeline) `17.6.0`, con perfiles para PC (`PC_RPAsset`) y móvil (`Mobile_RPAsset`) |
| Sistema de entrada | **Input System nuevo** `1.20.0` (*Active Input Handling = Input System Package*). El `Input.GetAxis` antiguo **no** funciona en este proyecto |
| Escena principal | `Assets/Scenes/SampleScene.unity` (la única incluida en *Build Settings*) |
| Control de versiones | Unity Version Control / Plastic SCM (carpeta `.plastic`) |
| Lenguaje | C# |

**Paquetes principales** (`Packages/manifest.json`): Input System, URP, AI Navigation, Timeline, uGUI, Visual Scripting, Test Framework, y los módulos de Terrain, Physics y Animation.

---

## 2. Estructura de carpetas

```
Assets/
├── Scenes/
│   └── SampleScene.unity              ← escena del juego
├── scripts/
│   ├── movimiento.cs                  ← mueve y anima al personaje
│   └── camaraSeguir.cs                ← cámara que sigue al personaje
├── animation/
│   └── myAnimation.controller         ← Animator Controller (Blend Tree)
├── Settings/                          ← configuración de URP y post-procesado
├── TutorialInfo/                      ← plantilla de Unity (se puede borrar)
│
├── X Bot@Angry Gesture.fbx            ← personaje + animación "quieto"
├── X Bot@Running.fbx                  ← animación correr
├── X Bot@Standing Run Left.fbx        ← animación correr de lado
├── X Bot@Jumping.fbx                  ← animación saltar (aún no usada)
│
├── New Terrain.asset                  ← datos del terreno (alturas y pintura)
├── NewLayer.terrainlayer              ← capa de terreno (césped con brillo)
├── NewLayer 1.terrainlayer            ← capa de terreno: césped
├── NewLayer 2.terrainlayer            ← capa de terreno: nieve
├── NewBrush.brush                     ← pincel personalizado para esculpir
├── cesped.png                         ← textura de césped
├── nieve.png                          ← textura de nieve (lisa)
├── d0c6c2b1-…-8fad23d59200.PNG        ← textura de nieve (con huellas)
└── InputSystem_Actions.inputactions   ← acciones de entrada por defecto
```

---

## 3. La escena (`SampleScene`)

La escena contiene 5 objetos en la raíz de la **Hierarchy**:

| Objeto | Posición | Rotación | Función |
|---|---|---|---|
| **Main Camera** | (10.0, 1.81, 7.87) | (20.9°, -3.1°, 0°) | Cámara del jugador |
| **Directional Light** | (0, 3, 0) | (50°, -30°, 0°) | Luz del sol |
| **Global Volume** | (0, 0, 0) | — | Efectos de post-procesado |
| **Terrain** | (0, 0, 0) | — | El mapa |
| **X Bot@Angry Gesture** | (10, 0, 10) | (0, 0, 0) | El personaje jugable |

```
          Z ▲
            │
     10 ────┼─────●  Personaje (10, 0, 10)
            │     ▲
            │     │  la cámara mira hacia +Z
   7.87 ────┼─────■  Cámara (10, 1.8, 7.87)
            │
            └──────────────────► X
          (0,0) esquina del terreno
```

---

## 4. El mapa (Terrain)

### 4.1 Objeto Terrain

El objeto **Terrain** tiene dos componentes:

| Componente | Configuración |
|---|---|
| **Terrain** | Datos: `New Terrain.asset` · Material: *TerrainLit* de URP · Pixel Error: `5` · Proyecta y recibe sombras · Árboles y detalles activos (aunque no se ha colocado ninguno) |
| **Terrain Collider** | Usa los mismos datos de terreno. Es lo que permite que el personaje **pise el suelo** en vez de atravesarlo |

### 4.2 Tamaño y resolución

| Propiedad | Valor | Significado |
|---|---|---|
| Ancho (X) | **1000 m** | El terreno va de X = 0 a X = 1000 |
| Largo (Z) | **1000 m** | El terreno va de Z = 0 a Z = 1000 |
| Altura máxima posible | **600 m** | Lo más alto que se puede subir con el pincel |
| Resolución del mapa de alturas | **513 × 513** puntos | Un punto de altura cada ~1.95 m |
| Resolución de la pintura (splatmap) | 512 × 512 | Precisión con la que se pintan las texturas |

> La esquina del terreno está en el origen **(0, 0, 0)** y crece hacia **X** y **Z** positivos. Por eso el personaje se puso en (10, 0, 10): para que quede **dentro** del terreno.

### 4.3 Elevaciones y depresiones (relieve)

Resultado de analizar el mapa de alturas guardado en `New Terrain.asset`:

| Dato | Valor |
|---|---|
| Altura mínima | 0 m |
| Altura máxima | **6.34 m** |
| Altura promedio | 0 m |
| Puntos elevados | **3 de 263 169** (menos del 0.01 %) |
| Ubicación del punto más alto | cerca de **(7.8, 7.8)**, en la esquina inicial del terreno |
| Depresiones | **Ninguna**: no hay zonas por debajo del nivel base |

**Conclusión:** el terreno **guardado es prácticamente plano**. Solo tiene unos pequeños picos de 2 a 6 m en la esquina (0, 0), probablemente pruebas con el pincel.

> ⚠️ **Si esculpiste montañas o hundimientos, no se guardaron.** El archivo `New Terrain.asset` no se ha modificado desde que se creó el proyecto. Los cambios del terreno se guardan con **File → Save Project**, no solo con Ctrl + S.

**Cómo se esculpe el relieve en Unity** (herramientas del Inspector del Terrain → *Paint Terrain*):

| Herramienta | Uso |
|---|---|
| **Raise or Lower Terrain** | Clic = subir (elevaciones / montañas). **Shift + clic = bajar** (depresiones / hoyos) |
| **Set Height** | Pone el terreno a una altura fija. Útil para crear un "nivel del suelo" sobre 0 y así poder **hundir** zonas por debajo |
| **Smooth Height** | Suaviza bordes y picos |
| **Stamp Terrain** | Estampa una forma con el pincel |

**Pincel personalizado `NewBrush`:** máscara circular estándar, caída (*falloff*) lineal del centro al borde, y escala de radio de **1.48**.

### 4.4 Texturas del terreno (Terrain Layers)

Hay **3 capas** creadas en el proyecto, pero el terreno **usa 2**:

| Capa | Textura | Tamaño del mosaico | Extras | ¿Asignada al terreno? |
|---|---|---|---|---|
| **NewLayer 1** | `cesped.png` (césped) | 2 × 2 m | — | ✅ Sí (capa 1, base) |
| **NewLayer 2** | `d0c6c2b1-….PNG` (nieve con huellas) | 2 × 2 m | — | ✅ Sí (capa 2) |
| **NewLayer** | `cesped.png` (césped) | 3 × 3 m | Metálico 0.39 · Suavidad 0.51 · Normal map | ❌ No |

**Distribución de la pintura:**

| Capa | Porcentaje del terreno |
|---|---|
| Césped (NewLayer 1) | **100 %** |
| Nieve (NewLayer 2) | 0 % (asignada, pero aún no se ha pintado) |

Es decir, todo el mapa está cubierto de **césped**. Para pintar nieve: selecciona el Terrain → *Paint Terrain* → **Paint Texture** → elige *NewLayer 2* y pinta sobre el terreno.

**Texturas disponibles:**

| Archivo | Descripción | ¿Se usa? |
|---|---|---|
| `cesped.png` | Césped verde con un **borde blanco** alrededor | Sí |
| `d0c6c2b1-….PNG` | Nieve con huellas, 1024 × 1024, repetible | Sí (en NewLayer 2) |
| `nieve.png` | Nieve lisa | No |

---

## 5. Iluminación y post-procesado

### Directional Light (sol)

| Propiedad | Valor |
|---|---|
| Tipo | Directional (simula el sol) |
| Color | Blanco, temperatura **5000 K** |
| Intensidad | **2** |
| Rotación | (50°, -30°, 0°): luz inclinada desde arriba |
| Sombras | **Soft Shadows** (sombras suaves) |

### Global Volume

Volumen **global** (afecta a toda la escena) con el perfil `SampleSceneProfile`:

| Efecto | Configuración | Qué hace |
|---|---|---|
| **Bloom** | Umbral 1 · Intensidad 0.25 | Resplandor en zonas muy brillantes |
| **Vignette** | Intensidad 0.2 · Suavidad 0.2 | Oscurece levemente los bordes de la pantalla |
| **Tonemapping** | Modo Neutral | Ajusta colores y brillo para que se vean naturales |
| **Motion Blur** | Incluido en el perfil | Desenfoque al moverse rápido |

---

## 6. El personaje

### 6.1 Modelo

- **Modelo:** *X Bot* de **Mixamo** (personaje humanoide de prueba).
- **Objeto en la escena:** `X Bot@Angry Gesture` en la posición **(10, 0, 10)**.
- Se usa el FBX de *Angry Gesture* porque es el que **genera el Avatar**; los demás FBX copian ese Avatar (ver 6.3).

### 6.2 Componentes del personaje

| Componente | Configuración | Para qué sirve |
|---|---|---|
| **Transform** | Posición (10, 0, 10) | Ubicación en el mapa |
| **Animator** | Controller: `myAnimation` · Avatar: `X Bot@Angry Gesture` · **Apply Root Motion: desactivado** | Reproduce las animaciones. Root Motion desactivado = el **script** decide cuánto se mueve, no la animación |
| **Rigidbody** | Masa 1 · Gravedad ✔ · No kinematic · **Freeze Rotation X, Y, Z** ✔ | Le da física y gravedad. Las rotaciones congeladas evitan que se caiga de lado |
| **Capsule Collider** | Centro (0, 0.9, 0) · Radio 0.3 · Altura 1.8 · Eje Y | "Cuerpo" físico. Choca con el Terrain Collider para que el personaje **no atraviese el suelo** |
| **movimiento** (script) | Velocidad Movimiento = **5** · Suavizado Animación = **10** | Lee el teclado, mueve al personaje y le dice al Animator qué animación mostrar |

```
 Capsule Collider (1.8 m de alto)
        ╭─╮   ← 1.8 m
        │ │
        │●│   ← centro a 0.9 m
        │ │
        ╰─╯   ← 0 m (pies, apoyados en el terreno)
```

### 6.3 Configuración de importación (Rig / Avatar)

Todos los FBX están importados como **Humanoid**, lo que permite reutilizar animaciones entre personajes humanoides.

| FBX | Animation Type | Avatar Definition | Clip | Loop |
|---|---|---|---|---|
| `X Bot@Angry Gesture` | Humanoid | **Create From This Model** (crea el Avatar) | Angry Gesture | ✔ |
| `X Bot@Running` | Humanoid | Copy From Other Avatar → Angry Gesture | Running | ✔ |
| `X Bot@Standing Run Left` | Humanoid | Copy From Other Avatar → Angry Gesture | Standing Run Left | ✔ |
| `X Bot@Jumping` | Humanoid | Copy From Other Avatar → Angry Gesture | Jumping | ✔ |

> **¿Qué es el Avatar?** Es el "mapa de huesos" del personaje (cabeza, brazos, piernas…). Las animaciones Humanoid **necesitan** un Avatar para saber qué hueso mover. Sin Avatar, el personaje se queda congelado.

---

## 7. Animaciones

### 7.1 Clips disponibles (de Mixamo)

| Clip | Descripción | ¿Se usa? |
|---|---|---|
| **Angry Gesture** | Gesto de enojo estando quieto | ✔ Animación de **reposo** (idle) |
| **Running** | Correr hacia adelante | ✔ Adelante y atrás |
| **Standing Run Left** | Correr de lado hacia la izquierda | ✔ Izquierda y derecha (espejada) |
| **Jumping** | Saltar | ❌ Importada pero sin usar |

### 7.2 Animator Controller (`myAnimation`)

**Parámetros:**

| Parámetro | Tipo | Lo controla | Rango |
|---|---|---|---|
| `xVal` | Float | Script `movimiento` | -1 (izquierda) … 1 (derecha) |
| `yVal` | Float | Script `movimiento` | -1 (atrás) … 1 (adelante) |
| `Blend` | Float | — | No se usa (Unity lo crea automáticamente) |

**Estados:** la capa *Base Layer* tiene un único estado, **Blend Tree**, que es el estado por defecto (velocidad 1).

### 7.3 Blend Tree

**Tipo:** `2D Simple Directional`, que mezcla animaciones según **dos parámetros** (`xVal`, `yVal`), como un joystick.

| Posición (xVal, yVal) | Clip | Mirror | Resultado |
|---|---|---|---|
| (0, 0) | Angry Gesture | — | **Quieto** |
| (0, 1) | Running | — | **Correr adelante** (W) |
| (0, -1) | Running | — | **Correr atrás** (S) |
| (-1, 0) | Standing Run Left | — | **Izquierda** (A) |
| (1, 0) | Standing Run Left | ✔ | **Derecha** (D): la misma animación en espejo |

```
                yVal
                 ▲
                 │  Running (0, 1)
                 │
 Run Left ───────●─────── Run Left espejo
 (-1, 0)    Angry Gesture     (1, 0)
              (0, 0)            ──► xVal
                 │
                 │  Running (0, -1)
```

Cuando presionas **W + D** a la vez, el punto queda en diagonal (≈ 0.7, 0.7) y Unity **mezcla** *Running* con *Run Left espejo*.

---

## 8. La cámara

### 8.1 Main Camera

| Propiedad | Valor |
|---|---|
| Posición | (10.0, 1.81, 7.87): ~2.1 m detrás y 1.8 m arriba del personaje |
| Rotación | (20.9°, -3.1°, 0°): mira ligeramente hacia abajo, al personaje |
| Proyección | Perspectiva, campo de visión **60°** |
| Clipping | Near 0.3 m · Far 1000 m |
| Fondo | Skybox |

### 8.2 Seguimiento del personaje

Existe el script **`camaraSeguir.cs`** (explicado en la sección 9.2), que hace que la cámara siga al personaje de forma suave.

> ⚠️ **Estado actual:** en la escena guardada, el script **todavía no está agregado** a la Main Camera, así que la cámara está **fija**. Para activarlo:
> 1. Selecciona **Main Camera** → *Add Component* → `camaraSeguir`.
> 2. Arrastra el personaje al campo **Objetivo**.
> 3. Guarda la escena (Ctrl + S).

---

## 9. Explicación del código

### 9.1 `movimiento.cs`: mover y animar al personaje

**Va en:** el personaje. **Necesita:** `Animator` (y opcionalmente `Rigidbody`).

#### Código completo

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

public class movimiento : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    public float suavizadoAnimacion = 10f;

    private Animator animator;
    private Rigidbody rb;

    private float inputXActual = 0f;
    private float inputYActual = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector2 entradaTeclado = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed)
                entradaTeclado.y += 1;

            if (Keyboard.current.sKey.isPressed ||
                Keyboard.current.downArrowKey.isPressed)
                entradaTeclado.y -= 1;

            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
                entradaTeclado.x -= 1;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
                entradaTeclado.x += 1;
        }

        // Normalizar para evitar mayor velocidad en diagonal
        entradaTeclado = entradaTeclado.normalized;

        Vector3 direccionMovimiento = new Vector3(
            entradaTeclado.x,
            0f,
            entradaTeclado.y
        );

        // Movimiento del personaje
        if (direccionMovimiento != Vector3.zero)
        {
            transform.Translate(
                direccionMovimiento * velocidadMovimiento * Time.deltaTime,
                Space.World
            );
        }

        // Actualizar parámetros de animación
        if (animator != null)
        {
            inputXActual = Mathf.Lerp(inputXActual, entradaTeclado.x,
                                      Time.deltaTime * suavizadoAnimacion);
            inputYActual = Mathf.Lerp(inputYActual, entradaTeclado.y,
                                      Time.deltaTime * suavizadoAnimacion);

            animator.SetFloat("xVal", inputXActual);
            animator.SetFloat("yVal", inputYActual);
        }
    }
}
```

#### Explicación por partes

**1. Librerías**
```csharp
using UnityEngine;              // Funciones básicas de Unity
using UnityEngine.InputSystem;  // Input System nuevo (para leer el teclado)
```

**2. Variables**

| Variable | Tipo | Visible en Inspector | Para qué |
|---|---|---|---|
| `velocidadMovimiento` | `public float` = 5 | ✔ | Metros por segundo que avanza el personaje |
| `suavizadoAnimacion` | `public float` = 10 | ✔ | Qué tan rápido cambia de una animación a otra (más alto = más brusco) |
| `animator` | `private Animator` | ✘ | Referencia al Animator para cambiar animaciones |
| `rb` | `private Rigidbody` | ✘ | Referencia al Rigidbody (se obtiene, pero el código **no la usa** todavía) |
| `inputXActual`, `inputYActual` | `private float` | ✘ | Valores suavizados que se envían al Animator |

> Las variables `public` aparecen en el Inspector y se pueden cambiar sin tocar el código.

**3. `Start()`: se ejecuta una sola vez al iniciar**
```csharp
animator = GetComponent<Animator>();
rb = GetComponent<Rigidbody>();
```
Busca en el **mismo objeto** los componentes Animator y Rigidbody y los guarda para usarlos después.

**4. `Update()`: se ejecuta en cada frame (60 veces por segundo, aprox.)**

**Paso A: leer el teclado**
```csharp
Vector2 entradaTeclado = Vector2.zero;   // empieza en (0, 0)
if (Keyboard.current.wKey.isPressed) entradaTeclado.y += 1;
...
```
`Keyboard.current` es el teclado conectado y `.isPressed` es `true` mientras la tecla está presionada. El resultado es un vector 2D:

| Tecla | entradaTeclado |
|---|---|
| Ninguna | (0, 0) |
| W / ↑ | (0, 1) |
| S / ↓ | (0, -1) |
| A / ← | (-1, 0) |
| D / → | (1, 0) |
| W + D | (1, 1) → normalizado (0.71, 0.71) |

`if (Keyboard.current != null)` evita un error si no hay teclado conectado.

**Paso B: normalizar**
```csharp
entradaTeclado = entradaTeclado.normalized;
```
Sin esto, en diagonal (1, 1) el vector mide 1.41 y el personaje iría **41 % más rápido**. Normalizar hace que siempre mida 1.

**Paso C: convertir de 2D a 3D**
```csharp
Vector3 direccionMovimiento = new Vector3(entradaTeclado.x, 0f, entradaTeclado.y);
```
En 3D el suelo es el plano **X-Z** (Y es la altura). Por eso la Y del teclado pasa a ser la **Z** del mundo, y la altura queda en 0.

**Paso D: mover**
```csharp
transform.Translate(direccionMovimiento * velocidadMovimiento * Time.deltaTime, Space.World);
```
- `direccionMovimiento * velocidadMovimiento`: dirección por velocidad (5 m/s).
- `* Time.deltaTime`: multiplica por el tiempo del frame (~0.016 s). Así la velocidad es **igual en cualquier computadora**, rápida o lenta.
- `Space.World`: mueve según los ejes del **mundo** (W = siempre hacia +Z), no según hacia dónde mira el personaje.

**Paso E: animar**
```csharp
inputXActual = Mathf.Lerp(inputXActual, entradaTeclado.x, Time.deltaTime * suavizadoAnimacion);
animator.SetFloat("xVal", inputXActual);
```
- `Mathf.Lerp(a, b, t)` acerca `a` hacia `b` un poco en cada frame. Así el valor no salta de 0 a 1 de golpe, sino que **sube gradualmente**, y la animación pasa suave de "quieto" a "correr".
- `animator.SetFloat("xVal", …)` envía el valor al parámetro `xVal` del Animator, y el **Blend Tree** elige y mezcla la animación.
- Los nombres `"xVal"` y `"yVal"` deben ser **idénticos** a los del Animator, con las mismas mayúsculas y minúsculas.

---

### 9.2 `camaraSeguir.cs`: cámara que sigue al personaje

**Va en:** la Main Camera.

```csharp
using UnityEngine;

public class camaraSeguir : MonoBehaviour
{
    public Transform objetivo;                              // El personaje a seguir
    public Vector3 distancia = new Vector3(0f, 2f, -4f);    // Posición respecto al personaje
    public float suavizado = 5f;                            // Más alto = sigue más rápido
    public float alturaMirada = 1.5f;                       // Altura a la que mira (cabeza)

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + distancia;

        transform.position = Vector3.Lerp(
            transform.position, posicionDeseada, suavizado * Time.deltaTime);

        transform.LookAt(objetivo.position + Vector3.up * alturaMirada);
    }
}
```

| Parte | Explicación |
|---|---|
| `objetivo` | El personaje que la cámara sigue. Se asigna arrastrándolo en el Inspector |
| `distancia` (0, 2, -4) | La cámara se coloca **2 m arriba** y **4 m detrás** del personaje |
| `LateUpdate()` | Se ejecuta **después** de todos los `Update()`. Así la cámara se mueve cuando el personaje ya se movió en ese frame, y se evitan temblores |
| `if (objetivo == null) return;` | Si no se asignó personaje, no hace nada (evita errores) |
| `Vector3.Lerp(...)` | Mueve la cámara **suavemente** hacia la posición deseada, en vez de pegarla de golpe |
| `transform.LookAt(...)` | Gira la cámara para que **mire** al personaje, a 1.5 m de altura (la cabeza) |

---

## 10. Cómo funciona todo junto

```
 ┌──────────────┐   W A S D    ┌─────────────────────────┐
 │   Teclado    │ ───────────► │  movimiento.cs (Update) │
 └──────────────┘              └───────────┬─────────────┘
                                           │
                 ┌─────────────────────────┼─────────────────────────┐
                 ▼                                                   ▼
   transform.Translate(...)                         animator.SetFloat("xVal"/"yVal")
   mueve al personaje en X-Z                                         │
                 │                                                   ▼
                 ▼                                       ┌───────────────────────┐
   ┌─────────────────────────────┐                       │ Animator: myAnimation │
   │ Rigidbody + Capsule Collider│                       │  └─ Blend Tree 2D     │
   │ gravedad, apoyo en el suelo │                       │     mezcla los clips  │
   └──────────────┬──────────────┘                       └───────────┬───────────┘
                  ▼                                                  ▼
   ┌─────────────────────────────┐                     Avatar Humanoid mueve los
   │ Terrain Collider (el mapa)  │                     huesos del X Bot
   └─────────────────────────────┘
                  │
                  ▼
   camaraSeguir.cs (LateUpdate) → la cámara sigue y mira al personaje
```

**Orden en cada frame:**
1. `movimiento.Update()` lee el teclado, mueve al personaje y actualiza `xVal` / `yVal`.
2. El **Animator** evalúa el Blend Tree y anima el esqueleto mediante el Avatar.
3. La **física** aplica la gravedad y mantiene al personaje sobre el Terrain Collider.
4. `camaraSeguir.LateUpdate()` coloca la cámara detrás del personaje (cuando esté asignada).

---

## 11. Controles

| Tecla | Acción | Animación |
|---|---|---|
| **W** / ↑ | Avanzar (+Z) | Running |
| **S** / ↓ | Retroceder (-Z) | Running |
| **A** / ← | Izquierda (-X) | Standing Run Left |
| **D** / → | Derecha (+X) | Standing Run Left (espejo) |
| Ninguna | Quieto | Angry Gesture (en loop) |

> En el editor, haz **clic dentro de la pestaña Game** después de darle ▶ Play; si no, el teclado no llega al juego.

---

## 12. Pendientes y observaciones

| # | Observación | Impacto | Sugerencia |
|---|---|---|---|
| 1 | El terreno guardado es **plano** (solo 3 pequeños picos) | El mapa no tiene relieve | Esculpir con *Raise or Lower Terrain* y guardar con **File → Save Project** |
| 2 | La capa de **nieve** está asignada pero **sin pintar** | Todo el mapa se ve de césped | Pintar con *Paint Texture* → NewLayer 2 |
| 3 | `camaraSeguir` **no está asignado** a la Main Camera | La cámara no sigue al personaje | Agregarlo y asignar el *Objetivo* (sección 8.2) |
| 4 | `cesped.png` tiene un **borde blanco** | Se ven líneas blancas en forma de cuadrícula en el terreno | Recortar la imagen o usar una textura *seamless* (repetible) |
| 5 | `NewLayer` usa `cesped.png` también como **Normal Map** | Iluminación incorrecta si se usa esa capa | Quitar el normal map o usar uno real. Actualmente no está asignada al terreno |
| 6 | `nieve.png` **no se usa** | — | Borrarla o crear una capa con ella |
| 7 | **Jumping** importada pero sin usar | No se puede saltar | Agregar un parámetro `Trigger` "saltar", un estado Jumping y la tecla Espacio en el script |
| 8 | Hacia **atrás** usa *Running* normal | El personaje retrocede corriendo hacia adelante | Poner **Time Scale = -1** en esa fila del Blend Tree, o usar una animación *Running Backward* |
| 9 | El personaje **no gira** hacia donde camina | Siempre mira al frente (+Z) | Rotar con `Quaternion.LookRotation(direccionMovimiento)` |
| 10 | Se mueve con `transform.Translate`, no con el `Rigidbody` | Puede atravesar paredes u objetos; `rb` no se usa | Mover con `rb.MovePosition(...)` en `FixedUpdate()` |
| 11 | Parámetro `Blend` sin usar en el Animator | Ninguno | Se puede borrar |
| 12 | Carpeta `TutorialInfo` de la plantilla | Ninguno | Se puede borrar |
| 13 | Nombres genéricos (`NewLayer 1`, `d0c6c2b1-….PNG`, `New Terrain`) | Difícil de identificar | Renombrar: `Capa_Cesped`, `Capa_Nieve`, `nieve_huellas.png`, `Mapa` |
