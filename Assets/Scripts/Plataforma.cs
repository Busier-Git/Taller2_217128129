using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controla la generación de contenido aleatorio al instanciar cada plataforma.
/// Al aparecer, genera un único elemento hijo: un zombie, un vehículo obstáculo
/// o una moneda, seleccionado aleatoriamente y ubicado en uno de los tres carriles.
/// </summary>
public class Plataforma : MonoBehaviour
{
    [Header("Prefabs de contenido")]
    /// <summary>Prefab del enemigo Zombie que puede aparecer en esta plataforma.</summary>
    public GameObject prefabZombie;

    /// <summary>Prefab del primer tipo de vehículo obstáculo.</summary>
    public GameObject prefabVehiculo1;

    /// <summary>Prefab del segundo tipo de vehículo obstáculo.</summary>
    public GameObject prefabVehiculo2;

    /// <summary>Prefab del tercer tipo de vehículo obstáculo.</summary>
    public GameObject prefabVehiculo3;

    /// <summary>Prefab de la moneda recolectable.</summary>
    public GameObject prefabMoneda;

    [Header("Posiciones de los 3 carriles (X local)")]
    /// <summary>
    /// Arreglo con las posiciones en el eje X de cada carril del camino.
    /// Por defecto: -3 (carril izquierdo), 0 (carril central), 3 (carril derecho).
    /// </summary>
    public float[] posicionesCarril = { -3f, 0f, 3f };

    [Header("Alturas separadas (Eje Y)")]
    /// <summary>
    /// Altura Y a la que aparecen los vehículos (obstáculos) sobre la plataforma.
    /// Se ajusta para que queden a ras del suelo de la calle.
    /// </summary>
    public float alturaVehiculos = 0f;

    /// <summary>
    /// Altura Y a la que aparecen los personajes (zombies) sobre la plataforma.
    /// Se ajusta para que queden a ras del suelo de la calle.
    /// </summary>
    public float alturaPersonajes = 0f;

    /// <summary>
    /// Altura Y a la que aparecen las monedas sobre la plataforma.
    /// Valor mayor para que la moneda "flote" por encima del suelo, visible al jugador.
    /// </summary>
    public float alturaMonedas = 1.2f;

    [Header("Posición Z relativa del spawn")]
    /// <summary>
    /// Desplazamiento en Z (hacia adelante) desde el centro de la plataforma
    /// para posicionar el spawn del elemento. Evita que aparezca al borde trasero.
    /// </summary>
    public float offsetZ = 5f;

    /// <summary>
    /// Arreglo con los ángulos de rotación Y posibles para los vehículos.
    /// 0° = frente, 90° = lado derecho, 180° = espalda, 270° = lado izquierdo.
    /// Se elige uno al azar para dar variedad visual a los obstáculos.
    /// </summary>
    private float[] rotacionesVehiculo = { 0f, 90f, 180f, 270f };

    /// <summary>
    /// Llama al método de generación de contenido al inicio de la plataforma.
    /// Se ejecuta automáticamente al instanciar el objeto en la escena.
    /// </summary>
    void Start()
    {
        SpawnElemento();
    }

    /// <summary>
    /// Selecciona y genera aleatoriamente un elemento hijo en la plataforma.
    /// Elige entre zombie, tres tipos de vehículo y moneda.
    /// Determina la altura correcta según el tipo, elige un carril aleatorio,
    /// calcula la rotación apropiada y finalmente instancia el objeto como hijo.
    /// </summary>
    void SpawnElemento()
    {
        // Seleccionar aleatoriamente el tipo de elemento (0=Zombie, 1-3=Vehículo, 4=Moneda)
        int tipo = Random.Range(0, 5);

        GameObject prefab = null;
        bool esVehiculo = false;
        bool esMoneda = false;

        // Asignar el prefab y banderas de tipo según el número aleatorio obtenido
        switch (tipo)
        {
            case 0: prefab = prefabZombie; break;
            case 1: prefab = prefabVehiculo1; esVehiculo = true; break;
            case 2: prefab = prefabVehiculo2; esVehiculo = true; break;
            case 3: prefab = prefabVehiculo3; esVehiculo = true; break;
            case 4: prefab = prefabMoneda; esMoneda = true; break;
        }

        if (prefab != null)
        {
            // Determinar la altura Y según el tipo de objeto
            float alturaFinal;
            if (esVehiculo)
                alturaFinal = alturaVehiculos;
            else if (esMoneda)
                alturaFinal = alturaMonedas;   // La moneda flota más alto
            else
                alturaFinal = alturaPersonajes;

            // Elegir un carril aleatorio entre los tres disponibles
            float x = posicionesCarril[Random.Range(0, posicionesCarril.Length)];

            // Calcular la posición global de spawn sumando offset al centro de la plataforma
            Vector3 posSpawn = transform.position + new Vector3(x, alturaFinal, offsetZ);

            // Calcular la rotación: los vehículos obtienen una orientación aleatoria,
            // el resto conserva la rotación del prefab original
            Quaternion rotacion;
            if (esVehiculo)
            {
                float rotY = rotacionesVehiculo[Random.Range(0, rotacionesVehiculo.Length)];
                rotacion = Quaternion.Euler(0f, rotY, 0f) * prefab.transform.rotation;
            }
            else
            {
                rotacion = prefab.transform.rotation;
            }

            // Instanciar el elemento y asignarlo como hijo de la plataforma
            // Al destruirse la plataforma, su hijo se destruirá automáticamente con ella
            GameObject hijo = Instantiate(prefab, posSpawn, rotacion);
            hijo.transform.parent = transform;
        }
    }
}