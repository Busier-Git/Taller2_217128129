using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gestiona la generación y eliminación dinámica de plataformas (suelos)
/// durante la partida para crear el efecto de carrera infinita.
/// Genera nuevas plataformas delante del jugador y destruye las que
/// quedan muy atrás, manteniendo siempre un camino extenso por delante.
/// </summary>
public class GeneradorPlataformas : MonoBehaviour
{
    [Header("Configuración")]
    /// <summary>
    /// Prefab del suelo/plataforma que se instanciará repetidamente.
    /// Debe asignarse desde el Inspector con el Prefab de la plataforma.
    /// </summary>
    public GameObject prefabPlataforma;

    /// <summary>
    /// Número de plataformas que se generan al inicio de la partida
    /// para crear un camino inicial suficiente antes de que el jugador avance.
    /// </summary>
    public int cantidadInicial = 15;

    /// <summary>
    /// Longitud de cada plataforma medida en el eje Z (hacia adelante).
    /// Determina cuánto desplaza el generador el punto de spawn de la siguiente plataforma.
    /// </summary>
    public float largoPlatforma = 20f;

    /// <summary>
    /// Cola (FIFO) que almacena las plataformas activas en orden de creación.
    /// Permite identificar y destruir fácilmente la plataforma más antigua (la de atrás).
    /// </summary>
    private Queue<GameObject> plataformas = new Queue<GameObject>();

    /// <summary>
    /// Posición Z actual del extremo frontal del camino generado.
    /// Cada nueva plataforma se instancia en esta posición y luego se avanza en largoPlatforma.
    /// </summary>
    private float posicionZ = 0f;

    /// <summary>
    /// Referencia al Transform del jugador, utilizado para monitorear su avance
    /// y decidir cuándo generar nuevas plataformas.
    /// Se obtiene automáticamente al inicio por tag "Player".
    /// </summary>
    private Transform jugador;

    /// <summary>
    /// Inicializa el generador: obtiene la referencia al jugador y
    /// genera la cantidad inicial de plataformas para el comienzo de la partida.
    /// </summary>
    void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        // Generar el camino inicial con cantidadInicial plataformas
        for (int i = 0; i < cantidadInicial; i++)
            GenerarNueva();
    }

    /// <summary>
    /// Ejecutado en cada frame. Evalúa si el jugador se ha acercado
    /// suficientemente al final del camino generado para crear una nueva plataforma
    /// y eliminar la más antigua (la más alejada hacia atrás).
    /// La condición usa un umbral de 12 plataformas por delante del jugador.
    /// </summary>
    void Update()
    {
        // Si el jugador está a menos de 12 plataformas del final del camino, genera una nueva
        if (jugador.position.z + largoPlatforma * 12 > posicionZ)
        {
            GenerarNueva();
            EliminarAntigua();
        }
    }

    /// <summary>
    /// Instancia una nueva plataforma en la posición Z actual del extremo del camino,
    /// la encola para rastrearla, y avanza la posición Z al final de la nueva plataforma.
    /// </summary>
    void GenerarNueva()
    {
        // Crear la plataforma en el extremo actual del camino (centrada en X=0, Y=0)
        Vector3 pos = new Vector3(0f, 0f, posicionZ);
        GameObject nueva = Instantiate(prefabPlataforma, pos, Quaternion.identity);

        // Registrar en la cola para poder eliminarla más adelante
        plataformas.Enqueue(nueva);

        // Avanzar el punto de spawn al final de la nueva plataforma
        posicionZ += largoPlatforma;
    }

    /// <summary>
    /// Extrae y destruye la plataforma más antigua de la cola (la más alejada hacia atrás).
    /// Se llama siempre que se genera una nueva plataforma para mantener
    /// el número de plataformas activas aproximadamente constante.
    /// </summary>
    void EliminarAntigua()
    {
        if (plataformas.Count > 0)
        {
            // Obtiene y elimina el elemento más antiguo de la cola (el primero ingresado)
            GameObject antigua = plataformas.Dequeue();
            Destroy(antigua);
        }
    }

    /// <summary>
    /// Limpia los objetos hijos activos cuando el GeneradorPlataformas es destruido
    /// (por ejemplo, al recargar la escena). Evita que queden objetos huérfanos en escena.
    /// </summary>
    void OnDestroy()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}