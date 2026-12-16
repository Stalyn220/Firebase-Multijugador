using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Netcode.Components;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public static class ConfiguracionArena
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Configurar()
    {
        if (SceneManager.GetActiveScene().name != "Arena")
        {
            return;
        }

        Terrain terreno = Object.FindAnyObjectByType<Terrain>();
        if (terreno != null)
        {
            terreno.gameObject.SetActive(false);
        }

        if (GameObject.Find("SueloArena") == null)
        {
            GameObject suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
            suelo.name = "SueloArena";
            suelo.transform.position = Vector3.zero;
            suelo.transform.localScale = new Vector3(2f, 1f, 2f);
        }

        GameObject personaje = GameObject.Find("X Bot@Angry Gesture");
        if (personaje != null)
        {
            personaje.transform.position = new Vector3(-4f, 0f, 0f);
        }

        Camera camara = Camera.main;
        if (camara == null)
        {
            camara = Object.FindAnyObjectByType<Camera>();
        }

        if (camara != null)
        {
            camara.transform.position = new Vector3(0f, 16f, -14f);
            camara.transform.rotation = Quaternion.Euler(49f, 0f, 0f);
        }

        ConfigurarMultijugador(personaje);
        ConfigurarCristales();
        ConfigurarInterfaz();
    }

    private static void ConfigurarMultijugador(GameObject modelo)
    {
        GameObject jugadorPrefab = Resources.Load<GameObject>("Prefabs/JugadorRed");
        if (jugadorPrefab == null)
        {
            Debug.LogError("Falta Assets/Resources/Prefabs/JugadorRed.prefab. Ejecuta Tools > Configuracion > Crear Prefab Jugador.");
            return;
        }

        NetworkManager manager = NetworkManager.Singleton;
        if (manager == null)
        {
            GameObject managerObject = new GameObject("NetworkManager");
            manager = managerObject.AddComponent<NetworkManager>();
        }

        UnityTransport transport = manager.GetComponent<UnityTransport>();
        if (transport == null)
        {
            transport = manager.gameObject.AddComponent<UnityTransport>();
        }

        transport.SetConnectionData("127.0.0.1", 7777, "0.0.0.0");
        manager.NetworkConfig = new NetworkConfig
        {
            NetworkTransport = transport,
            PlayerPrefab = jugadorPrefab
        };

        if (modelo != null)
        {
            modelo.SetActive(false);
        }
    }

    private static void ConfigurarCristales()
    {
        if (GameObject.Find("Cristales") != null)
        {
            return;
        }

        GameObject contenedor = new GameObject("Cristales");
        Mesh mallaCristal = CrearMallaCristal();
        Material materialCristal = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        materialCristal.color = new Color(0.15f, 0.75f, 1f, 1f);
        materialCristal.EnableKeyword("_EMISSION");
        materialCristal.SetColor("_EmissionColor", new Color(0.05f, 0.35f, 0.8f, 1f));

        Vector3[] posiciones =
        {
            new Vector3(-6f, 0.7f, -6f),
            new Vector3(-6f, 0.7f, 6f),
            new Vector3(6f, 0.7f, -6f),
            new Vector3(6f, 0.7f, 6f),
            new Vector3(0f, 0.7f, -8f),
            new Vector3(0f, 0.7f, 8f)
        };

        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject cristal = new GameObject();
            cristal.name = "Cristal_" + (i + 1);
            cristal.transform.SetParent(contenedor.transform);
            cristal.transform.position = posiciones[i];
            cristal.transform.localScale = new Vector3(0.8f, 1.15f, 0.8f);

            MeshFilter meshFilter = cristal.AddComponent<MeshFilter>();
            meshFilter.sharedMesh = mallaCristal;
            MeshRenderer renderizador = cristal.AddComponent<MeshRenderer>();
            renderizador.sharedMaterial = materialCristal;

            CristalRed cristalRed = cristal.AddComponent<CristalRed>();
            cristalRed.Identificador = i;
        }
    }

    private static Mesh CrearMallaCristal()
    {
        Mesh mesh = new Mesh();
        mesh.name = "MallaCristalOctaedro";
        mesh.vertices = new[]
        {
            new Vector3(0f, 0.5f, 0f),
            new Vector3(0f, -0.5f, 0f),
            new Vector3(-0.5f, 0f, 0f),
            new Vector3(0f, 0f, 0.5f),
            new Vector3(0.5f, 0f, 0f),
            new Vector3(0f, 0f, -0.5f)
        };
        mesh.triangles = new[]
        {
            0, 2, 3, 0, 3, 4, 0, 4, 5, 0, 5, 2,
            1, 3, 2, 1, 4, 3, 1, 5, 4, 1, 2, 5
        };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void ConfigurarInterfaz()
    {
        if (GameObject.Find("InterfazJuego") != null)
        {
            return;
        }

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystem = eventSystemObject.AddComponent<EventSystem>();
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
        {
            BaseInputModule[] inputModules = eventSystem.GetComponents<BaseInputModule>();
            foreach (BaseInputModule inputModule in inputModules)
            {
                inputModule.enabled = false;
            }

            eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        GameObject canvasObject = new GameObject("InterfazJuego");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("PanelAcceso");
        panel.transform.SetParent(canvasObject.transform, false);
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 1f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.anchoredPosition = new Vector2(15f, -15f);
        panelRect.sizeDelta = new Vector2(430f, 190f);
        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.04f, 0.06f, 0.1f, 0.86f);

        MarcadorRed marcador = canvasObject.AddComponent<MarcadorRed>();
        ControladorInterfaz controlador = canvasObject.AddComponent<ControladorInterfaz>();
        controlador.marcador = marcador;
        controlador.firebase = canvasObject.AddComponent<ResultadosFirebase>();
        marcador.textoMarcador = CrearTexto(canvasObject.transform, "Marcador", 24,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -25f), new Vector2(500f, 80f));

        marcador.textoEstado = CrearTexto(canvasObject.transform, "Estado", 18,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-15f, -15f), new Vector2(400f, 40f));
        marcador.textoEstado.text = "Firebase: iniciando...";
        marcador.textoConexion = CrearTexto(canvasObject.transform, "Conexion", 16,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-15f, -42f), new Vector2(400f, 30f));

        marcador.botonGuardar = CrearBoton(canvasObject.transform, "Guardar resultado",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-115f, 100f));

        marcador.botonCargar = CrearBoton(canvasObject.transform, "Cargar resultado",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-115f, 50f));

        marcador.botonHost = CrearBoton(canvasObject.transform, "Host",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(85f, 100f));

        marcador.botonClient = CrearBoton(canvasObject.transform, "Client",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(85f, 50f));

        CrearTexto(canvasObject.transform, "IP del Host (misma PC: 127.0.0.1)", 16,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 193f), new Vector2(290f, 26f));
        marcador.direccionHost = CrearCampo(canvasObject.transform, "DireccionHost",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 150f), 260f);
        marcador.direccionHost.text = "127.0.0.1";

        marcador.botonIniciarSesion = CrearBoton(canvasObject.transform, "Iniciar sesion",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(45f, -135f));

        marcador.botonCrearCuenta = CrearBoton(canvasObject.transform, "Crear cuenta",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(230f, -135f));

        marcador.correo = CrearCampo(canvasObject.transform, "Correo",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(45f, -35f));

        marcador.contrasena = CrearCampo(canvasObject.transform, "Contrasena",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(45f, -80f));

        marcador.contrasena.contentType = TMP_InputField.ContentType.Password;
        marcador.correo.placeholder = CrearPlaceholder(marcador.correo.transform, "Correo electrónico");
        marcador.contrasena.placeholder = CrearPlaceholder(marcador.contrasena.transform, "Contraseña");
        marcador.resultadoGuardado = CrearTexto(canvasObject.transform, "Resultado guardado", 16,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-15f, -78f), new Vector2(350f, 50f));
    }

    private static TMP_Text CrearPlaceholder(Transform padre, string texto)
    {
        GameObject objeto = new GameObject("Placeholder");
        objeto.transform.SetParent(padre, false);
        RectTransform recto = objeto.AddComponent<RectTransform>();
        recto.anchorMin = Vector2.zero;
        recto.anchorMax = Vector2.one;
        recto.offsetMin = new Vector2(10f, 2f);
        recto.offsetMax = new Vector2(-8f, -2f);

        TextMeshProUGUI placeholder = objeto.AddComponent<TextMeshProUGUI>();
        placeholder.text = texto;
        placeholder.fontSize = 16f;
        placeholder.alignment = TextAlignmentOptions.MidlineLeft;
        placeholder.color = new Color(0.3f, 0.3f, 0.3f, 1f);
        return placeholder;
    }

    private static TMP_Text CrearTexto(Transform padre, string nombre, int tamano,
        Vector2 anclajeMin, Vector2 anclajeMax, Vector2 posicion, Vector2 dimensiones)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        RectTransform recto = objeto.AddComponent<RectTransform>();
        recto.anchorMin = anclajeMin;
        recto.anchorMax = anclajeMax;
        recto.pivot = anclajeMin;
        recto.anchoredPosition = posicion;
        recto.sizeDelta = dimensiones;

        TextMeshProUGUI texto = objeto.AddComponent<TextMeshProUGUI>();
        texto.text = nombre;
        texto.fontSize = tamano;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = Color.white;
        return texto;
    }

    private static Button CrearBoton(Transform padre, string texto,
        Vector2 anclajeMin, Vector2 anclajeMax, Vector2 posicion)
    {
        GameObject objeto = new GameObject(texto);
        objeto.transform.SetParent(padre, false);
        RectTransform recto = objeto.AddComponent<RectTransform>();
        recto.anchorMin = anclajeMin;
        recto.anchorMax = anclajeMax;
        recto.pivot = anclajeMin;
        recto.anchoredPosition = posicion;
        recto.sizeDelta = new Vector2(160f, 40f);

        Image imagen = objeto.AddComponent<Image>();
        imagen.color = new Color(0.12f, 0.12f, 0.12f, 0.95f);
        Button boton = objeto.AddComponent<Button>();

        TextMeshProUGUI etiqueta = CrearTexto(objeto.transform, "Etiqueta", 16,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).GetComponent<TextMeshProUGUI>();
        etiqueta.text = texto;
        etiqueta.rectTransform.offsetMin = Vector2.zero;
        etiqueta.rectTransform.offsetMax = Vector2.zero;

        return boton;
    }

    private static TMP_InputField CrearCampo(Transform padre, string nombre,
        Vector2 anclajeMin, Vector2 anclajeMax, Vector2 posicion, float ancho = 340f)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        RectTransform recto = objeto.AddComponent<RectTransform>();
        recto.anchorMin = anclajeMin;
        recto.anchorMax = anclajeMax;
        recto.pivot = anclajeMin;
        recto.anchoredPosition = posicion;
        recto.sizeDelta = new Vector2(ancho, 36f);

        Image fondo = objeto.AddComponent<Image>();
        fondo.color = new Color(0.95f, 0.95f, 0.95f, 0.95f);
        TMP_InputField campo = objeto.AddComponent<TMP_InputField>();

        GameObject textoObjeto = new GameObject("Texto");
        textoObjeto.transform.SetParent(objeto.transform, false);
        RectTransform textoRecto = textoObjeto.AddComponent<RectTransform>();
        textoRecto.anchorMin = Vector2.zero;
        textoRecto.anchorMax = Vector2.one;
        textoRecto.offsetMin = new Vector2(10f, 2f);
        textoRecto.offsetMax = new Vector2(-8f, -2f);
        TextMeshProUGUI texto = textoObjeto.AddComponent<TextMeshProUGUI>();
        texto.text = "";
        texto.fontSize = 16f;
        texto.color = Color.black;

        campo.textViewport = textoRecto;
        campo.textComponent = texto;
        return campo;
    }
}
