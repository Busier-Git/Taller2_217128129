using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controla el seguimiento de la cámara al jugador durante la partida.
/// La cámara sigue al jugador en los ejes X (lateral) y Z (avance),
/// manteniendo fija su posición en Y para no generar movimiento brusco
/// con los saltos del jugador.
/// </summary>
public class Camara : MonoBehaviour
{
    [Header("Referencia")]
    /// <summary>
    /// Transform del objeto Jugador al que seguirá la cámara.
    /// Debe asignarse desde el Inspector arrastrando el GameObject del jugador.
    /// </summary>
    public Transform jugador;

    [Header("Offset de la cámara")]
    /// <summary>
    /// Desplazamiento relativo de la cámara respecto al jugador.
    /// </summary>
    public Vector3 offset = new Vector3(0f, 5f, -8f);

    [Header("Suavizado")]
    /// <summary>
    /// Velocidad para el movimiento suave de la cámara.
    /// </summary>
    public float velocidadSuavizado = 10f;

    /// <summary>
    /// Vector que almacena la posición objetivo calculada en cada frame, hacia la cual se interpola la posición actual de la cámara.
    /// </summary>
    private Vector3 posicionObjetivo;

    /// <summary>
    /// Actualiza la posición de la cámara después de que todos los objetos
    /// han sido movidos. Calcula la posición objetivo siguiendo X y Z del jugador, y aplica suavizado mediante Lerp.
    /// </summary>
    void LateUpdate()
    {
        // Calculamos la posición objetivo: sigue X y Z del jugador, Y se mantiene fija
        // para que la cámara no suba y baje con los saltos del jugador
        posicionObjetivo = new Vector3(
            jugador.position.x + offset.x,   // Sigue el movimiento lateral del jugador
            transform.position.y,            // Y fija: la cámara no reacciona a los saltos
            jugador.position.z + offset.z    // Sigue el avance del jugador hacia adelante
        );

        // Interpolación suave: mueve la cámara gradualmente hacia la posición objetivo
        transform.position = Vector3.Lerp(
            transform.position,
            posicionObjetivo,
            velocidadSuavizado * Time.deltaTime
        );
    }
}
