using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MarcadorRed : MonoBehaviour
{
    [HideInInspector] public TMP_Text textoMarcador;
    [HideInInspector] public TMP_Text textoEstado;
    [HideInInspector] public TMP_Text textoConexion;
    [HideInInspector] public TMP_Text resultadoGuardado;
    [HideInInspector] public TMP_InputField correo;
    [HideInInspector] public TMP_InputField contrasena;
    [HideInInspector] public TMP_InputField direccionHost;
    [HideInInspector] public TMP_InputField campoContrasena;
    [HideInInspector] public Button botonIniciarSesion;
    [HideInInspector] public Button botonCrearCuenta;
    [HideInInspector] public Button botonHost;
    [HideInInspector] public Button botonClient;
    [HideInInspector] public Button botonGuardar;
    [HideInInspector] public Button botonCargar;

    private float siguienteActualizacion;

    private void Start()
    {
        campoContrasena = contrasena;
        botonGuardar.interactable = false;
        botonHost.interactable = false;
        botonClient.interactable = false;
        botonCargar.interactable = false;
    }

    private void Update()
    {
        if (Time.unscaledTime < siguienteActualizacion)
        {
            return;
        }

        siguienteActualizacion = Time.unscaledTime + 0.5f;

        JugadorRed[] jugadores = FindObjectsByType<JugadorRed>()
            .Where(jugador => jugador.IsSpawned)
            .OrderBy(jugador => jugador.OwnerClientId)
            .ToArray();

        JugadorRed local = jugadores.FirstOrDefault(jugador => jugador.IsOwner);
        System.Text.StringBuilder marcador = new System.Text.StringBuilder();
        marcador.AppendLine(local != null
            ? $"Diamantes recogidos: {local.Puntos.Value}/6"
            : "Pulsa Host para iniciar");

        for (int i = 0; i < jugadores.Length; i++)
        {
            JugadorRed jugador = jugadores[i];
            int puntos = jugador.Puntos.Value;
            string etiquetaLocal = jugador.IsOwner ? " (Local)" : "";
            marcador.AppendLine($"Jugador {i + 1}{etiquetaLocal}: {puntos}");
        }

        if (textoMarcador != null)
        {
            textoMarcador.text = marcador.Length > 0 ? marcador.ToString() : "Esperando jugadores...";
        }

        if (botonGuardar != null)
        {
            botonGuardar.interactable = local != null && local.Puntos.Value >= 6;
        }

        if (textoConexion != null)
        {
            textoConexion.text = NetworkManager.Singleton != null && NetworkManager.Singleton.IsConnectedClient
                ? "Conectado"
                : "Desconectado";
        }
    }
}
