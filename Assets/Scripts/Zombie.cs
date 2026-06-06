using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controla el comportamiento del enemigo Zombie.
/// El zombie avanza en línea recta hacia la cámara (dirección -Z, hacia el jugador)
/// a velocidad constante desde el momento en que aparece en la escena.
/// Al ser destruido (por una bala), reproduce un sonido en su posición.
/// </summary>
public class Zombie : MonoBehaviour
{
    /// <summary>
    /// Velocidad de movimiento del zombie en unidades/segundo hacia el jugador (-Z).
    /// Determina cuán rápido se acerca el zombie al jugador.
    /// Se puede ajustar desde el Inspector para balancear la dificultad.
    /// </summary>
    public float velocidad = 3f;

    /// <summary>
    /// Clip de audio que se reproduce en la posición del zombie al ser eliminado.
    /// Se usa AudioSource.PlayClipAtPoint para que el sonido continúe
    /// aunque el objeto ya haya sido destruido.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public AudioClip sonidoMuerte;

    /// <summary>
    /// Ejecutado en cada frame. Mueve al zombie en dirección -Z (hacia la pantalla,
    /// hacia el jugador) a velocidad constante usando Transform.Translate en espacio global (Space.World).
    /// Esto garantiza que el zombie siempre vaya en la dirección -Z del mundo,
    /// independientemente de su rotación local.
    /// </summary>
    void Update()
    {
        transform.Translate(Vector3.back * velocidad * Time.deltaTime, Space.World);
    }

    /// <summary>
    /// Se llama automáticamente por Unity cuando el objeto es destruido.
    /// Reproduce el sonido de muerte en la posición donde estaba el zombie,
    /// usando PlayClipAtPoint (que funciona aunque el objeto ya no exista).
    /// Se dispara tanto cuando la bala destruye al zombie como si se elimina por otros medios.
    /// </summary>
    void OnDestroy()
    {
        if (sonidoMuerte)
            AudioSource.PlayClipAtPoint(sonidoMuerte, transform.position);
    }
}