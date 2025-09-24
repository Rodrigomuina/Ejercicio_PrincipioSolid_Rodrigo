using UnityEngine;
using UnityEngine.EventSystems;

public class DetectarClick : MonoBehaviour, IPointerClickHandler
{
    public CambiarColor accion;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (accion != null)
        {
            accion.EjecutarCambio();
        }
    }
}
