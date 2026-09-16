using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// public class GameOverManager : MonoBehaviour
// {
//     [Header("Referencias Jugadores")]
//     public VidaJugador vidaJugador1;
//     public VidaJugador2 vidaJugador2;

//     [Header("UI Game Over")]
//     public GameObject panelGameOver;

//     [Header("Audio")]
//     public AudioSource audioSource;
//     public AudioClip musicaGameOver;

//     private bool gameOverActivado = false;

//     void Start()
//     {
//         if (panelGameOver != null) panelGameOver.SetActive(false);
//     }

//     void Update()
//     {
//         if (gameOverActivado) return;

//         bool j1Muerto = vidaJugador1 != null && vidaJugador1.estaMuerto;
//         bool j2Muerto = vidaJugador2 != null && vidaJugador2.estaMuerto;

//         if (j1Muerto && j2Muerto)
//             StartCoroutine(ActivarGameOver());
//     }

//     IEnumerator ActivarGameOver()
//     {
//         gameOverActivado = true;
//         yield return new WaitForSeconds(1f);
//         Time.timeScale = 0f;
    
//         // Detener música actual y poner la de Game Over
//         AudioListener.pause = true; // pausa todos los audios del juego
//         if (audioSource != null && musicaGameOver != null)
//         {
//             audioSource.ignoreListenerPause = true; // este sí se escucha aunque el juego esté pausado
//         audioSource.clip = musicaGameOver;
//         audioSource.Play();
//         }
    
//         if (panelGameOver != null) panelGameOver.SetActive(true);
//     }

//     public void Reintentar()
//     {
//         AudioListener.pause = false;
//         Time.timeScale = 1f;
//         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
//     }

//     public void MenuPrincipal()
//     {
//         AudioListener.pause = false;
//         Time.timeScale = 1f;
//         SceneManager.LoadScene(0); // cambia el 0 por el índice de tu menú principal
//     }
    
// }


public class GameOverManager : MonoBehaviour
{
    [Header("Referencias Jugadores")]
    public VidaJugador vidaJugador1;
    public VidaJugador2 vidaJugador2;

    [Header("UI Game Over")]
    public GameObject panelGameOver;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip musicaGameOver;

    private bool gameOverActivado = false;

    void Start()
    {
        if (panelGameOver != null) panelGameOver.SetActive(false);
    }

    void Update()
    {
        // 1. SI EL GAME OVER YA SE ACTIVÓ: Escuchar entradas de Mando / Teclado
        if (gameOverActivado)
        {
            // Reintentar: Tecla R, Enter, Espacio, Botón A (Xbox) o Botón Start (Xbox)
            bool inputReintentar = Input.GetKeyDown(KeyCode.R) || 
                                   Input.GetKeyDown(KeyCode.Return) || 
                                   Input.GetKeyDown(KeyCode.Space) || 
                                   Input.GetKeyDown(KeyCode.JoystickButton0) || 
                                   Input.GetKeyDown(KeyCode.JoystickButton7);

            // Menú Principal: Tecla Escape, Botón B (Xbox) o Botón Select/Back (Xbox)
            bool inputMenu = Input.GetKeyDown(KeyCode.Escape) || 
                             Input.GetKeyDown(KeyCode.JoystickButton1) || 
                             Input.GetKeyDown(KeyCode.JoystickButton6);

            if (inputReintentar)
            {
                Reintentar();
            }
            else if (inputMenu)
            {
                MenuPrincipal();
            }

            return; // Bloquea la verificación de vida si ya acabó el juego
        }

        // 2. VERIFICAR SI DEBE ACTIVARSE EL GAME OVER
        bool j1Muerto = vidaJugador1 != null && vidaJugador1.estaMuerto;
        bool j2Muerto = vidaJugador2 != null && vidaJugador2.estaMuerto;

        bool debeActivarGameOver = false;

        // Si el Jugador 2 existe y está activo en la escena, deben morir ambos
        if (vidaJugador2 != null && vidaJugador2.gameObject.activeInHierarchy)
        {
            debeActivarGameOver = j1Muerto && j2Muerto;
        }
        else // Si solo está el Jugador 1
        {
            debeActivarGameOver = j1Muerto;
        }

        if (debeActivarGameOver)
        {
            StartCoroutine(ActivarGameOver());
        }
    }

    IEnumerator ActivarGameOver()
    {
        gameOverActivado = true;
        yield return new WaitForSeconds(1f);
        Time.timeScale = 0f;
    
        // Detener música actual y poner la de Game Over
        AudioListener.pause = true; // pausa todos los audios del juego
        if (audioSource != null && musicaGameOver != null)
        {
            audioSource.ignoreListenerPause = true; // este sí se escucha aunque el juego esté pausado
            audioSource.clip = musicaGameOver;
            audioSource.Play();
        }
    
        if (panelGameOver != null) panelGameOver.SetActive(true);
    }

    public void Reintentar()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MenuPrincipal()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // cambia el 0 por el índice de tu menú principal
    }
}