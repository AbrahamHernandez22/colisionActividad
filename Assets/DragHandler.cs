using UnityEngine;
using UnityEngine.EventSystems;

public class DragHandler : MonoBehaviour, IDragHandler
{
    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Me están arrastrando");
        // Esta línea es la clave: asigna la posición del mouse al objeto
        transform.position = eventData.position;
    }
} 