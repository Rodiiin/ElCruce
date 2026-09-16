using UnityEngine;
using UnityEngine.SceneManagement; 
public class MainMenu : MonoBehaviour
{
    public string nombreNivelInicial = "Nivel0";

    void Update()
    {
        // --- CONTROLES PARA INICIAR EL JUEGO ---
        // Acepta: Enter, Espacio, Tecla E, Botón A (Xbox) o Botón Start (Xbox)
        bool inputJugar = Input.GetKeyDown(KeyCode.Return) || 
                          Input.GetKeyDown(KeyCode.Space) || 
                          Input.GetKeyDown(KeyCode.E) || 
                          Input.GetKeyDown(KeyCode.JoystickButton0) || // Botón A
                          Input.GetKeyDown(KeyCode.JoystickButton7);   // Botón Start

        // --- CONTROLES PARA SALIR DEL JUEGO ---
        // Acepta: Tecla Escape, Botón B (Xbox) o Botón Select/Back (Xbox)
        bool inputSalir = Input.GetKeyDown(KeyCode.Escape) || 
                          Input.GetKeyDown(KeyCode.JoystickButton1) || // Botón B
                          Input.GetKeyDown(KeyCode.JoystickButton6);   // Botón Select

        if (inputJugar)
        {
            Play();
        }
        else if (inputSalir)
        {
            Quit();
        }
    }

    public void Play()
    {
        SceneManager.LoadScene(nombreNivelInicial);
    }

        public void Quit()
    {
        Application.Quit();
    }
}