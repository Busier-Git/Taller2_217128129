using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controla el comportamiento de los proyectiles disparados por el jugador.
/// Se encarga de moverlos hacia adelante, destruirlos tras un tiempo límite
/// y gestionar las colisiones con enemigos y obstáculos.
/// </summary>
public class Bala : MonoBehaviour
{
    /// <summary>
    /// Velocidad de desplazamiento del proyectil en unidades/segundo.
    /// Se aplica como impulso inicial en el eje Z (hacia adelante).
    /// </summary>
    public float velocidad = 20f;

    /// <summary>
    /// Tiempo de vida máximo del proyectil en segundos.
    /// Si no impacta ningún objeto, se autodestruye al cumplirse este tiempo.
    /// </summary>
    public float tiempoVida = 3f;

    /// <summary>
    /// Referencia al componente Rigidbody del proyectil.
    /// Se usa para controlar la física (velocidad y gravedad).
    /// </summary>
    private Rigidbody rb;

    /// <summary>
    /// Inicializa el proyectil al momento de ser instanciado:
    /// obtiene el Rigidbody, desactiva la gravedad y aplica la velocidad inicial.
    /// También programa la autodestrucción por tiempo.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Desactivamos la gravedad explícitamente para que el proyectil viaje en línea recta
        rb.useGravity = false;

        // Le damos el impulso constante hacia adelante (eje Z global)
        rb.velocity = Vector3.forward * velocidad;

        // Auto-destrucción por tiempo: si no golpea nada, se elimina tras tiempoVida segundos
        Destroy(gameObject, tiempoVida);
    }

    /// <summary>
    /// Se ejecuta cuando el proyectil entra en contacto con otro Collider en modo Trigger.
    /// Si impacta un enemigo, notifica al GameManager para sumar puntaje.
    /// Destruye al objeto impactado y al propio proyectil.
    /// </summary>
    /// <param name="other">El Collider del objeto con el que colisionó el proyectil.</param>
    void OnTriggerEnter(Collider other)
    {
        // Solo reacciona si el objeto impactado es un Enemigo o un Obstáculo
        if (other.CompareTag("Enemy") || other.CompareTag("Obstacle"))
        {
            // Si es un enemigo, se le notifica al GameManager para sumar puntos
            if (other.CompareTag("Enemy"))
            {
                GameManager gm = FindObjectOfType<GameManager>();
                if (gm) gm.SumarPuntajeEnemigo();
            }

            // Destruir el objeto impactado (enemigo u obstáculo)
            Destroy(other.gameObject);

            // Destruir el propio proyectil al impactar
            Destroy(gameObject);
        }
    }
}