using UnityEngine;

public class MovimientoMRU : MonoBehaviour
{
    [Header("Configuración MRU")]
    public float velocidadConstante = 5f;

    void Update()
    {
        // 1. Capturar la entrada del teclado (Flechas o WASD)
        float entradaH = Input.GetAxis("Horizontal"); // Eje X
        float entradaV = Input.GetAxis("Vertical");   // Eje Z

        // 2. Definir la dirección del movimiento basada en el input
        Vector3 direccion = new Vector3(entradaH, 0, entradaV).normalized;

        // 3. Aplicar la fórmula de MRU: Posición final = Posición inicial + Velocidad * Tiempo
        // Transform.position actúa como x_i y modificamos su valor directamente
        transform.position += direccion * velocidadConstante * Time.deltaTime;
    }
}