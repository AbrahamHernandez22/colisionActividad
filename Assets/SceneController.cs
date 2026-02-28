using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Librería para controlar el texto

public class SceneController : MonoBehaviour
{
    // Arrastra aquí tu objeto de texto desde la jerarquía
    public TextMeshProUGUI miTexto;

    // --- Tus funciones originales ---
    public void GoToGame()
    {
        Debug.Log("Botón Play presionado");
        SceneManager.LoadScene("SampleScene"); // Carga la escena de juego
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Carga el menú principal
    }

    // --- Nuevas funciones del tutorial ---

    // 1. Control de fuentes: cambia el tamaño del texto
    public void CambiarTamano(float nuevoTamano)
    {
        if (miTexto != null)
        {
            // Forzamos a que el tamaño sea exactamente lo que dice el slider
            miTexto.fontSize = nuevoTamano;

            // Esto te dirá en la Consola exactamente qué tamaño está recibiendo
            Debug.Log("Tamaño actual: " + nuevoTamano);
        }
    }

    // 2. Navegación: función para cerrar la app
    public void Salir()
    {
        Debug.Log("Saliendo...");
        Application.Quit();
    }
}