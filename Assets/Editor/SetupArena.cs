using UnityEditor;
using UnityEditor.SceneManagement;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SetupArena
{
    private const string PlayerPrefabPath = "Assets/Resources/Prefabs/JugadorRed.prefab";
    private const string PlayerModelPath = "Assets/X Bot@Angry Gesture.fbx";

    [InitializeOnLoadMethod]
    private static void RegistrarCreacionAutomatica()
    {
        EditorApplication.playModeStateChanged += estado =>
        {
            if (estado == PlayModeStateChange.EnteredEditMode)
            {
                EditorApplication.delayCall += CrearPrefabSiHaceFalta;
            }
        };
        EditorApplication.delayCall += CrearPrefabSiHaceFalta;
    }

    private static void CrearPrefabSiHaceFalta()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode
            || AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) != null)
        {
            return;
        }

        CrearPrefabJugador();
    }

    [MenuItem("Tools/Configuracion/Crear Prefab Jugador")]
    public static void CrearPrefabJugador()
    {
        GameObject modelo = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerModelPath);
        if (modelo == null)
        {
            Debug.LogError("No se encontro el modelo del jugador en " + PlayerModelPath);
            return;
        }

        CrearCarpetaSiHaceFalta("Assets/Resources");
        CrearCarpetaSiHaceFalta("Assets/Resources/Prefabs");

        GameObject jugador = (GameObject)PrefabUtility.InstantiatePrefab(modelo);
        jugador.name = "JugadorRed";
        jugador.transform.position = Vector3.zero;
        jugador.transform.rotation = Quaternion.identity;

        CharacterController controlador = jugador.GetComponent<CharacterController>();
        if (controlador == null)
        {
            controlador = jugador.AddComponent<CharacterController>();
        }
        controlador.enabled = false;
        controlador.height = 1.8f;
        controlador.radius = 0.3f;
        controlador.center = new Vector3(0f, 0.9f, 0f);

        jugador.AddComponent<NetworkObject>();
        jugador.AddComponent<NetworkTransformPropietario>();
        JugadorRed jugadorRed = jugador.AddComponent<JugadorRed>();
        jugadorRed.animator = jugador.GetComponentInChildren<Animator>();

        PrefabUtility.SaveAsPrefabAsset(jugador, PlayerPrefabPath, out bool guardado);
        Object.DestroyImmediate(jugador);
        if (!guardado)
        {
            Debug.LogError("No se pudo crear el prefab de jugador.");
            return;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Prefab de jugador creado en " + PlayerPrefabPath);
    }

    private static void CrearCarpetaSiHaceFalta(string ruta)
    {
        if (AssetDatabase.IsValidFolder(ruta))
        {
            return;
        }

        int separador = ruta.LastIndexOf('/');
        CrearCarpetaSiHaceFalta(ruta.Substring(0, separador));
        AssetDatabase.CreateFolder(ruta.Substring(0, separador), ruta.Substring(separador + 1));
    }

    [MenuItem("Tools/Configuracion/Crear Arena")]
    public static void CrearArena()
    {
        CrearPrefabJugador();
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");

        if (SceneManager.GetActiveScene().name == "SampleScene")
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            GameObject personaje = GameObject.Find("X Bot@Angry Gesture");
            if (personaje != null)
            {
                personaje.transform.position = new Vector3(-4f, 0f, 0f);
            }

            Terrain terreno = Object.FindFirstObjectByType<Terrain>();
            if (terreno != null)
            {
                terreno.gameObject.SetActive(false);
            }

            GameObject suelo = GameObject.Find("SueloArena");
            if (suelo == null)
            {
                suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
                suelo.name = "SueloArena";
            }

            suelo.transform.position = Vector3.zero;
            suelo.transform.rotation = Quaternion.identity;
            suelo.transform.localScale = new Vector3(2f, 1f, 2f);

            Camera camara = Camera.main;
            if (camara == null)
            {
                camara = Object.FindFirstObjectByType<Camera>();
            }

            if (camara != null)
            {
                camara.transform.position = new Vector3(0f, 16f, -14f);
                camara.transform.rotation = Quaternion.Euler(49f, 0f, 0f);
            }

            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/Arena.unity");
        }

        Scene arena = EditorSceneManager.OpenScene("Assets/Scenes/Arena.unity");
        SceneManager.SetActiveScene(arena);

        SceneAsset escenaArena = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Arena.unity");
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(AssetDatabase.GetAssetPath(escenaArena), true)
        };

        EditorSceneManager.SaveScene(arena);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Configuracion inicial de Arena completada.");
    }
}
