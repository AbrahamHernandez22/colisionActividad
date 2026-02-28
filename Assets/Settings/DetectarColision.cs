using UnityEngine;

public class DetectarColision : MonoBehaviour
{
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Al usar OnCollision, usamos collision.gameObject para saber con qué chocamos
        Debug.Log("CHOCÓ físicamente con: " + collision.gameObject.name);
    }

    
    private void OnCollisionStay2D(Collision2D collision)
    {
        Debug.Log("SIGUE CHOCANDO con: " + collision.gameObject.name);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("DEJÓ DE CHOCAR con: " + collision.gameObject.name);
    }
}