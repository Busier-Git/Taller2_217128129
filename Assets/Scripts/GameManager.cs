using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Clase central de control del juego. Gestiona el puntaje, las monedas,
/// el estado de la partida, la música de fondo y la UI.
/// Actúa como intermediario entre los distintos scripts del juego.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("UI - Puntaje")]
    /// <summary>
    /// Componente TextMeshPro que muestra el puntaje total en pantalla.
    /// El puntaje se calcula sumando la distancia recorrida y los puntos por enemigos.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public TextMeshProUGUI textoPuntaje;

    /// <summary>
    /// Componente TextMeshPro que muestra el contador de monedas recolectadas.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public TextMeshProUGUI textoMonedas;

    [Header("Menú de Derrota")]
    /// <summary>
    /// Panel de UI que se activa cuando el jugador pierde la partida.
    /// Contiene el botón de reinicio y la pantalla de Game Over.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public GameObject menuDerrota;

    [Header("Audio")]
    /// <summary>
    /// Clip de audio que se reproduce en bucle durante la partida activa.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public AudioClip musicaJuego;

    /// <summary>
    /// Clip de audio que se reproduce una sola vez cuando el jugador pierde.
    /// Debe asignarse desde el Inspector.
    /// </summary>
    public AudioClip musicaDerrota;

    /// <summary>
    /// Componente AudioSource del GameManager para reproducir la música.
    /// Se obtiene automáticamente al inicio mediante GetComponent.
    /// </summary>
    private AudioSource audioSource;

    /// <summary>
    /// Contador interno de monedas recolectadas por el jugador en la partida actual.
    /// Se incrementa mediante el método SumarMoneda().
    /// </summary>
    private int monedas = 0;

    /// <summary>
    /// Almacena los puntos extra obtenidos al eliminar enemigos.
    /// Se suma al puntaje de distancia para calcular el puntaje total.
    /// Se incrementa con SumarPuntajeEnemigo().
    /// </summary>
    private float puntajeExtra = 0f;

    /// <summary>
    /// Indica si la partida está activa (true) o ha terminado (false).
    /// Evita que se ejecute lógica de juego después de una derrota.
    /// </summary>
    private bool juegoActivo = true;

    /// <summary>
    /// Referencia al Transform del jugador, usado para calcular el puntaje
    /// de distancia en base a su posición en el eje Z.
    /// Se obtiene automáticamente al inicio por tag "Player".
    /// </summary>
    private Transform jugador;

    /// <summary>
    /// Inicializa el estado del juego al comenzar la escena:
    /// obtiene referencias, oculta el menú de derrota,
    /// inicia la música de fondo y resetea la UI.
    /// </summary>
    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
        audioSource = GetComponent<AudioSource>();
        menuDerrota.SetActive(false);

        // Reproducir música de fondo en bucle
        if (musicaJuego)
        {
            audioSource.clip = musicaJuego;
            audioSource.loop = true;
            audioSource.Play();
        }

        // Inicializar textos de UI en cero
        ActualizarTextosUI(0f);
    }

    /// <summary>
    /// Ejecutado en cada frame mientras la partida está activa.
    /// Calcula el puntaje total (distancia del jugador + puntos extra por enemigos)
    /// y actualiza la interfaz de usuario.
    /// </summary>
    void Update()
    {
        if (!juegoActivo) return;

        // Puntaje total = posición Z del jugador (distancia recorrida) + puntos por enemigos eliminados
        float puntajeTotal = jugador.position.z + puntajeExtra;

        ActualizarTextosUI(puntajeTotal);
    }

    /// <summary>
    /// Incrementa en 1 el contador de monedas del jugador.
    /// Llamado por el script del jugador al colisionar con una moneda (tag "Coin").
    /// </summary>
    public void SumarMoneda()
    {
        monedas++;
    }

    /// <summary>
    /// Añade 50 puntos al puntaje extra por haber eliminado un enemigo.
    /// Llamado por el script Bala cuando destruye un objeto con tag "Enemy".
    /// Los puntos se acumulan en puntajeExtra para persistir entre frames.
    /// </summary>
    public void SumarPuntajeEnemigo()
    {
        puntajeExtra += 50f;
    }

    /// <summary>
    /// Actualiza los textos de la UI con el puntaje y monedas actuales.
    /// </summary>
    /// <param name="puntajeTotal">Valor numérico del puntaje total a mostrar.</param>
    private void ActualizarTextosUI(float puntajeTotal)
    {
        textoPuntaje.text = "PUNTUACIÓN: " + Mathf.FloorToInt(puntajeTotal).ToString("D8");
        textoMonedas.text = "MONEDAS: " + monedas.ToString("D2");
    }

    /// <summary>
    /// Activa el estado de derrota: congela el tiempo del juego,
    /// muestra el menú de derrota y cambia la música.
    /// Solo se ejecuta una vez, verificando que el juego esté activo.
    /// Puede ser llamado por Player al colisionar con Enemy u Obstacle.
    /// </summary>
    public void PerderPartida()
    {
        if (!juegoActivo) return;
        juegoActivo = false;

        // Congelar el tiempo del juego (detiene físicas, animaciones, etc.)
        Time.timeScale = 0f;

        // Mostrar el panel de Game Over
        menuDerrota.SetActive(true);

        // Detener la música de juego y reproducir la música de derrota
        audioSource.Stop();
        if (musicaDerrota)
            audioSource.PlayOneShot(musicaDerrota);
    }

    /// <summary>
    /// Reinicia la partida recargando la escena activa desde el principio.
    /// Restaura el timeScale a 1 antes de cargar para evitar que la escena
    /// quede congelada (Time.timeScale queda en 0 al perder).
    /// Asignado al botón "Reiniciar" del menú de derrota.
    /// </summary>
    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}