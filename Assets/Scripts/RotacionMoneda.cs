using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Aplica una rotación continua al objeto moneda sobre el eje Y,
/// generando el efecto visual de que la moneda "gira" constantemente en el aire.
/// Esto la hace visualmente más atractiva y fácil de identificar en el escenario.
/// </summary>
public class RotacionMoneda : MonoBehaviour
{
    /// <summary>
    /// Velocidad angular de rotación de la moneda en grados por segundo.
    /// Se multiplica por Time.deltaTime para garantizar una rotación fluida
    /// e independiente de la tasa de frames del sistema.
    /// </summary>
    [Tooltip("Velocidad a la que gira la moneda")]
    public float velocidadGiro = 100f;

    /// <summary>
    /// Ejecutado en cada frame. Rota el objeto moneda sobre el eje Y global
    /// a la velocidad definida en velocidadGiro, logrando la animación de giro continuo.
    /// Se usa Space.World para que la rotación sea en el espacio global,
    /// independiente de cómo esté orientado el objeto padre.
    /// </summary>
    void Update()
    {
        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
    }
}
