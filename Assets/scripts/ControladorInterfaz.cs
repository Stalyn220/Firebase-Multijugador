using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class ControladorInterfaz : MonoBehaviour
{
    [HideInInspector] public MarcadorRed marcador;
    [HideInInspector] public ResultadosFirebase firebase;

    private async void Start()
    {
        marcador.botonIniciarSesion.onClick.AddListener(() => _ = IniciarSesion());
        marcador.botonCrearCuenta.onClick.AddListener(() => _ = CrearCuenta());
        marcador.botonHost.onClick.AddListener(IniciarHost);
        marcador.botonClient.onClick.AddListener(IniciarClient);
        marcador.botonGuardar.onClick.AddListener(() => _ = Guardar());
        marcador.botonCargar.onClick.AddListener(() => _ = Cargar());

        marcador.botonIniciarSesion.interactable = false;
        marcador.botonCrearCuenta.interactable = false;
        marcador.botonHost.interactable = false;
        marcador.botonClient.interactable = false;
        marcador.botonCargar.interactable = false;

        await firebase.InicializarAsync();
        marcador.textoEstado.text = firebase.Mensaje;
        marcador.botonIniciarSesion.interactable = firebase.FirebaseDisponible;
        marcador.botonCrearCuenta.interactable = firebase.FirebaseDisponible;
    }

    private async Task IniciarSesion()
    {
        marcador.botonIniciarSesion.interactable = false;
        marcador.textoEstado.text = "Iniciando sesion...";

        bool iniciado = await firebase.IniciarSesionAsync(
            marcador.correo.text,
            marcador.contrasena.text);

        marcador.textoEstado.text = firebase.Mensaje;
        marcador.botonIniciarSesion.interactable = !iniciado;
        marcador.botonHost.interactable = iniciado;
        marcador.botonClient.interactable = iniciado;
        marcador.botonCargar.interactable = iniciado;
    }

    private async Task CrearCuenta()
    {
        marcador.botonCrearCuenta.interactable = false;
        marcador.textoEstado.text = "Creando cuenta...";

        bool creada = await firebase.CrearCuentaAsync(
            marcador.correo.text,
            marcador.contrasena.text);

        marcador.textoEstado.text = firebase.Mensaje;
        marcador.botonCrearCuenta.interactable = !creada;
        marcador.botonIniciarSesion.interactable = !creada;
        marcador.botonHost.interactable = creada;
        marcador.botonClient.interactable = creada;
        marcador.botonCargar.interactable = creada;
    }

    private void IniciarHost()
    {
        if (NetworkManager.Singleton != null)
        {
            bool iniciado = NetworkManager.Singleton.StartHost();
            marcador.textoEstado.text = iniciado ? "Host iniciado" : "No se pudo iniciar Host";
        }
    }

    private void IniciarClient()
    {
        if (NetworkManager.Singleton == null)
        {
            marcador.textoEstado.text = "NetworkManager no esta disponible";
            return;
        }

        string direccion = marcador.direccionHost.text.Trim();
        if (!IPAddress.TryParse(direccion, out _))
        {
            marcador.textoEstado.text = "Escribe una direccion IPv4 valida para el Host";
            return;
        }

        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        if (transport == null)
        {
            marcador.textoEstado.text = "Falta Unity Transport en NetworkManager";
            return;
        }

        transport.SetConnectionData(direccion, 7777, "0.0.0.0");
        bool iniciado = NetworkManager.Singleton.StartClient();
        marcador.textoEstado.text = iniciado
            ? "Conectando a " + direccion + ":7777..."
            : "No se pudo iniciar Client";
    }

    private async Task Guardar()
    {
        marcador.botonGuardar.interactable = false;
        JugadorRed[] jugadores = FindObjectsByType<JugadorRed>()
            .Where(jugador => jugador.IsSpawned && jugador.IsOwner)
            .ToArray();

        if (jugadores.Length == 0)
        {
            marcador.resultadoGuardado.text = "No existe un jugador local";
            return;
        }

        await firebase.GuardarResultadoAsync(jugadores[0].Puntos.Value);
        marcador.resultadoGuardado.text = firebase.Mensaje;
    }

    private async Task Cargar()
    {
        marcador.botonCargar.interactable = false;
        int? puntos = await firebase.CargarResultadoAsync();
        marcador.resultadoGuardado.text = puntos.HasValue
            ? $"Resultado recuperado: {puntos.Value}"
            : firebase.Mensaje;
        marcador.botonCargar.interactable = firebase.SesionIniciada;
    }
}
