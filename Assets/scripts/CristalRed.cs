using Unity.Netcode;
using UnityEngine;

public class CristalRed : MonoBehaviour
{
    [SerializeField] private float distanciaRecoleccion = 1.35f;
    private bool recogido;
    public int Identificador { get; set; }

    private void Update()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer || recogido)
        {
            return;
        }

        JugadorRed[] jugadores = FindObjectsByType<JugadorRed>();
        foreach (JugadorRed jugador in jugadores)
        {
            if (!jugador.IsSpawned)
            {
                continue;
            }

            Vector2 posicionJugador = new Vector2(jugador.transform.position.x, jugador.transform.position.z);
            Vector2 posicionCristal = new Vector2(transform.position.x, transform.position.z);
            if (Vector2.Distance(posicionJugador, posicionCristal) <= distanciaRecoleccion)
            {
                recogido = true;
                jugador.RegistrarCristalRecolectado(Identificador);
                return;
            }
        }
    }

    public void RecogerLocalmente()
    {
        recogido = true;
        gameObject.SetActive(false);
    }
}
