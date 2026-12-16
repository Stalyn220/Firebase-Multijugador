using UnityEngine;

// Pon este script en la Main Camera y arrastra el personaje al campo "Objetivo".
public class camaraSeguir : MonoBehaviour
{
    public Transform objetivo;                              // El personaje a seguir
    public Vector3 distancia = new Vector3(0f, 2f, -4f);    // Posición de la cámara respecto al personaje
    public float suavizado = 5f;                            // Más alto = sigue más rápido
    public float alturaMirada = 1.5f;                       // A qué altura del personaje mira (cabeza ≈ 1.5)

    void LateUpdate()
    {
        if (objetivo == null) return;

        // Posición deseada: detrás y arriba del personaje
        Vector3 posicionDeseada = objetivo.position + distancia;

        // Moverse suavemente hacia esa posición
        transform.position = Vector3.Lerp(
            transform.position,
            posicionDeseada,
            suavizado * Time.deltaTime
        );

        // Mirar siempre al personaje
        transform.LookAt(objetivo.position + Vector3.up * alturaMirada);
    }
}
