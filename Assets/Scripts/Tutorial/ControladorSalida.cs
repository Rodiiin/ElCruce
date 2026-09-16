using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorSalida : MonoBehaviour
{
    public GameObject panelConfirmacion; // Arrastra el Panel_ConfirmacionSalida aquí
    public GameObject iconoE;            // Un texto o imagen que diga "Presiona E"
    public string nombreSiguienteNivel = "Nivel_1";
    
    private bool estaCerca = false;

    void Update()
    {

        // Botones para ABRIR la confirmación: Tecla E, Espacio, o Botón A / X del control
        bool inputAbrir = Input.GetKeyDown(KeyCode.E) || 
                          Input.GetKeyDown(KeyCode.Space) || 
                          Input.GetKeyDown(KeyCode.JoystickButton0) || // Botón A (Xbox)
                          Input.GetKeyDown(KeyCode.JoystickButton2);   // Botón X (Xbox)

        // Botones para ACEPTAR en el menú: Enter o Botón A del control
        bool inputAceptar = Input.GetKeyDown(KeyCode.Return) || 
                            Input.GetKeyDown(KeyCode.JoystickButton0);

        // Botones para CANCELAR en el menú: Escape o Botón B / Y del control
        bool inputCancelar = Input.GetKeyDown(KeyCode.Escape) || 
                             Input.GetKeyDown(KeyCode.JoystickButton1) || // Botón B (Xbox)
                             Input.GetKeyDown(KeyCode.JoystickButton3);   // Botón Y (Xbox)

        // 1. Si el panel de confirmación YA está abierto
        if (panelConfirmacion != null && panelConfirmacion.activeSelf)
        {
            if (inputAceptar)
            {
                BotonAceptar();
            }
            else if (inputCancelar)
            {
                BotonCancelar();
            }
            return; // Bloquea la apertura repetida
        }

        // 2. Si estoy cerca de la puerta y presiono el botón de interacción
        if (estaCerca && inputAbrir)
        {
            AbrirMenu();
        }
    }

    void AbrirMenu()
    {
        if (panelConfirmacion != null) panelConfirmacion.SetActive(true);
        if (iconoE != null) iconoE.SetActive(false); // Ocultamos la E mientras el menú está abierto
        Time.timeScale = 0f;    // Pausamos el tiempo
    }

    // --- FUNCIONES PARA LOS BOTONES ---

    public void BotonAceptar()
    {
        Time.timeScale = 1f; // ¡Muy importante reanudar el tiempo!
        SceneManager.LoadScene(nombreSiguienteNivel);
    }

    public void BotonCancelar()
    {
        if (panelConfirmacion != null) panelConfirmacion.SetActive(false);
        Time.timeScale = 1f; // Reanudamos el juego
        if (estaCerca && iconoE != null) iconoE.SetActive(true); // Volvemos a mostrar el icono
    }

    // --- DETECTAR SI EL JUGADOR ESTÁ EN LA PUERTA ---

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Player2"))
        {
            estaCerca = true;
            if (iconoE != null) iconoE.SetActive(true); // Aparece el aviso de interacción
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Player2"))
        {
            estaCerca = false;
            if (iconoE != null) iconoE.SetActive(false);
            if (panelConfirmacion != null) panelConfirmacion.SetActive(false); // Cierra menú si se aleja
            Time.timeScale = 1f; // Asegura que el tiempo no quede congelado
        }
    }
}
