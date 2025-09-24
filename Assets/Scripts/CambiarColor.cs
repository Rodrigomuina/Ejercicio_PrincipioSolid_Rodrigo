using UnityEngine;
using UnityEngine.UI;


public class CambiarColor : MonoBehaviour
{
    public Image imagen;
    private bool estaRojo = false;
    public void EjecutarCambio()
    {
        if (estaRojo)
        {
            imagen.color = Color.gray;
            estaRojo = false;
        }
        else
        {
          imagen.color = Color.red;
            estaRojo = true;
        }

    }
        
}
