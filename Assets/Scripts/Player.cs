using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla todas las mecánicas del jugador: movimiento lateral, avance constante,
/// salto, disparo de proyectiles, detección de colisiones con enemigos y obstáculos,
/// y recolección de monedas. Se comunica con el GameManager para reportar eventos
/// relevantes (perder, recolectar moneda).
/// </summary>
public class Player : MonoBehaviour
{
    [Header("Movimiento")]
    /// <summary>
    /// Velocidad de avance constante del jugador en el eje Z (hacia adelante),
    /// en unidades/segundo. El jugador nunca se detiene mientras la partida esté activa.
    /// </summary>
    public float velocidadAvance = 8f;

    /// <summary>
    /// Velocidad de desplazamiento lateral (eje X) al presionar A o D,
    /// en unidades/segundo.
    /// </summary>
    public float velocidadLateral = 5f;

    /// <summary>
    /// Fuerza del impulso aplicado al Rigidbody al saltar.
    /// Se aplica en modo ForceMode.Impulse para un salto instantáneo.
    /// </summary>
    public float fuerzaSalto = 6f;

    [Header("Disparo")]
    /// <summary>
    /// Prefab del proyectil (Bala) que se instancia al disparar con la tecla F.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public GameObject prefabBala;

    /// <summary>
    /// Transform del punto de origen del disparo (boca del arma).
    /// Las balas se instancian en esta posición. Debe asignarse desde el Inspector.
    /// </summary>
    public Transform puntoDisparo;

    /// <summary>
    /// Tiempo mínimo en segundos entre cada disparo.
    /// Evita que el jugador lance balas de forma continua (cadencia máxima).
    /// </summary>
    public float cooldownDisparo = 0.5f;

    /// <summary>
    /// Almacena el tiempo (Time.time) del último disparo realizado.
    /// Se compara con el tiempo actual para respetar el cooldown entre disparos.
    /// </summary>
    private float tiempoUltimoDisparo;

    [Header("Audio")]
    /// <summary>
    /// Clip de sonido que se reproduce cada vez que el jugador dispara.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public AudioClip sonidoDisparo;

    /// <summary>
    /// Componente AudioSource del jugador para reproducir sonidos de disparo.
    /// Se obtiene automáticamente al inicio mediante GetComponent.
    /// </summary>
    private AudioSource audioSource;

    [Header("Límites laterales")]
    /// <summary>
    /// Límite máximo de desplazamiento lateral en valor absoluto.
    /// El jugador no puede moverse más allá del limiteX en el eje X,
    /// evitando que salga de los bordes del camino.
    /// </summary>
    public float limiteX = 4f;

    /// <summary>
    /// Componente Rigidbody del jugador para el control físico del movimiento.
    /// Se obtiene automáticamente al inicio mediante GetComponent.
    /// </summary>
    private Rigidbody rb;

    /// <summary>
    /// Indica si el jugador está en contacto con el suelo (true) o en el aire (false).
    /// Controla que el salto solo se pueda ejecutar cuando el jugador está en tierra.
    /// </summary>
    private bool estaEnSuelo = true;

    /// <summary>
    /// Bandera que indica si la partida ha terminado.
    /// Cuando es true, se bloquean todos los inputs del jugador.
    /// Se activa al perder la partida.
    /// </summary>
    private bool juegoTerminado = false;

    /// <summary>
    /// Referencia al GameManager de la escena para reportar eventos
    /// (perder partida, sumar moneda). Se obtiene automáticamente al inicio.
    /// </summary>
    private GameManager gameManager;

    /// <summary>
    /// Inicializa los componentes necesarios (Rigidbody, AudioSource, GameManager)
    /// al comenzar la partida.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        gameManager = FindObjectOfType<GameManager>();
    }

    /// <summary>
    /// Ejecutado en cada frame. Gestiona el movimiento lateral (A/D),
    /// el avance constante, los límites del mapa, el salto (Space) y el disparo (F).
    /// No hace nada si el juego ha terminado (juegoTerminado = true).
    /// </summary>
    void Update()
    {
        // Bloquear todos los inputs si el juego terminó
        if (juegoTerminado) return;

        // --- Movimiento lateral ---
        float inputX = 0f;
        if (Input.GetKey(KeyCode.A)) inputX = -1f;   // Mover a la izquierda
        if (Input.GetKey(KeyCode.D)) inputX = 1f;    // Mover a la derecha

        // Construir el vector de velocidad: lateral (X) + vertical del Rigidbody + avance constante (Z)
        Vector3 movimiento = new Vector3(
            inputX * velocidadLateral,
            rb.velocity.y,       // Conservar la velocidad Y (gravedad/salto en curso)
            velocidadAvance      // Avance constante hacia adelante
        );
        rb.velocity = movimiento;

        // Clampear posición X para evitar que el jugador salga de los límites laterales
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -limiteX, limiteX),
            transform.position.y,
            transform.position.z
        );

        // --- Salto ---
        // Solo salta si Space está presionado Y el jugador está en el suelo
        if (Input.GetKeyDown(KeyCode.Space) && estaEnSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            estaEnSuelo = false;  // Evita doble salto hasta volver al suelo
        }

        // --- Disparo ---
        // Solo dispara si F está presionado Y ha pasado el cooldown desde el último disparo
        if (Input.GetKeyDown(KeyCode.F) &&
            Time.time >= tiempoUltimoDisparo + cooldownDisparo)
        {
            Disparar();
        }
    }

    /// <summary>
    /// Instancia una bala en la posición del puntoDisparo con orientación neutra
    /// y reproduce el sonido de disparo.
    /// La bala se dirige siempre hacia adelante por su propia velocidad inicial.
    /// </summary>
    void Disparar()
    {
        if (prefabBala != null && puntoDisparo != null)
        {
            // Instanciar la bala en el punto de disparo, orientada hacia +Z
            Instantiate(prefabBala, puntoDisparo.position, Quaternion.identity);

            // Registrar el tiempo del disparo para el control de cooldown
            tiempoUltimoDisparo = Time.time;

            // Reproducir sonido de disparo si está asignado
            if (sonidoDisparo != null)
                audioSource.PlayOneShot(sonidoDisparo);
        }
    }

    /// <summary>
    /// Se ejecuta al producirse una colisión física con otro objeto (no Trigger).
    /// Maneja tres casos: aterrizaje en el suelo (habilita salto),
    /// colisión con obstáculo según la altura relativa (aterrizaje seguro encima o derrota),
    /// y colisión directa con un enemigo (derrota inmediata).
    /// </summary>
    /// <param name="col">Datos de la colisión con el objeto impactado.</param>
    void OnCollisionEnter(Collision col)
    {
        // 1. Colisión con el suelo del camino: habilita el salto
        if (col.gameObject.CompareTag("Ground"))
        {
            estaEnSuelo = true;
        }

        // 2. Colisión con un obstaculo (vehículo)
        if (col.gameObject.CompareTag("Obstacle"))
        {
            // Si el jugador está más de 0.5 unidades por encima del obstáculo,
            // significa que aterrizó encima → se permite saltar desde allí
            if (transform.position.y > col.transform.position.y + 0.5f)
            {
                estaEnSuelo = true;  // Puede saltar desde arriba del vehículo
            }
            else
            {
                // Colisión lateral o frontal → el jugador pierde la partida
                if (gameManager != null)
                    gameManager.PerderPartida();
            }
        }

        // 3. Colisión directa con un enemigo (zombie) → derrota inmediata
        if (col.gameObject.CompareTag("Enemy"))
        {
            if (gameManager != null)
                gameManager.PerderPartida();
        }
    }

    /// <summary>
    /// Se ejecuta al entrar en un Collider marcado como Trigger.
    /// Detecta la recolección de monedas (tag "Coin"):
    /// notifica al GameManager y destruye la moneda.
    /// </summary>
    /// <param name="other">El Collider Trigger con el que se produjo la superposición.</param>
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            if (gameManager != null)
                gameManager.SumarMoneda();
            Destroy(other.gameObject);   // Eliminar la moneda de la escena al recolectarla
        }
    }

    /// <summary>
    /// Detiene completamente al jugador al finalizar la partida.
    /// Activa la bandera juegoTerminado (bloquea inputs) y resetea la velocidad del Rigidbody.
    /// Puede ser llamado externamente por el GameManager.
    /// </summary>
    public void DetenerJugador()
    {
        juegoTerminado = true;
        rb.velocity = Vector3.zero;
    }
}