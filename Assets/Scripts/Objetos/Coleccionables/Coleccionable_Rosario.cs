using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coleccionable_Rosario : MonoBehaviour
{
    [Header("Configuracion UI")]
    public GameObject panelLogro; // Arrastra aqui el Panel_Logro

    private bool recolectado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos si quien lo toca es el jugador
        if ((collision.CompareTag("Player") || collision.CompareTag("Player2")) && !recolectado)
        {
            recolectado = true;
            MostrarLogro();
        }
    }

    void MostrarLogro()
    {
        // Mostramos el panel y pausamos el tiempo
        if (panelLogro != null) panelLogro.SetActive(true);
        Time.timeScale = 0f;
    }

    void Update()
    {
        // Acepta: Espacio, Enter, Tecla E, Botón A (Xbox) o Botón X (Xbox)
        bool inputContinuar = Input.GetKeyDown(KeyCode.Space) || 
                              Input.GetKeyDown(KeyCode.Return) || 
                              Input.GetKeyDown(KeyCode.E) || 
                              Input.GetKeyDown(KeyCode.JoystickButton0) || // Botón A (Xbox)
                              Input.GetKeyDown(KeyCode.JoystickButton2);   // Botón X (Xbox)

        // Si el panel está activo y presionan cualquiera de estos botones, reanudamos
        if (recolectado && inputContinuar)
        {
            Continuar();
        }
    }

    void Continuar()
    {
        Time.timeScale = 1f; // Reanudamos el tiempo
        if (panelLogro != null) panelLogro.SetActive(false);
        Destroy(gameObject); // El rosario desaparece de la escena
    }
}
