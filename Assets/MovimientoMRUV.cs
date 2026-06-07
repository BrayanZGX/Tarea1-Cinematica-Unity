using UnityEngine;

public class MovimientoMRUV : MonoBehaviour
{
    [Header("Configuración MRUV")]
    public float aceleracion = 3f;
    public float desaceleracion = 4f;
    public float velocidadMaxima = 10f;

    private Vector3 velocidadActual = Vector3.zero;

    void Update()
    {
        // 1. Capturar la entrada del teclado
        float entradaH = Input.GetAxis("Horizontal");
        float entradaV = Input.GetAxis("Vertical");

        Vector3 direccionEntrada = new Vector3(entradaH, 0, entradaV).normalized;

        // 2. Implementación de Fórmulas Matemáticas
        if (direccionEntrada.magnitude > 0)
        {
            // v_f = v_i + a * dt (Aumentar velocidad con aceleración)
            velocidadActual += direccionEntrada * aceleracion * Time.deltaTime;
            
            // Limitamos a la velocidad máxima permitida
            velocidadActual = Vector3.ClampMagnitude(velocidadActual, velocidadMaxima);
        }
        else
        {
            // Si el usuario no presiona nada, aplicamos desaceleración para frenado fluido
            velocidadActual = Vector3.MoveTowards(velocidadActual, Vector3.zero, desaceleracion * Time.deltaTime);
        }

        // 3. x_f = x_i + v * dt (Actualizar la posición con la velocidad calculada)
        transform.position += velocidadActual * Time.deltaTime;
    }
}