using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ButtonsGrowAndShirnk : MonoBehaviour , IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private UnityEvent playmusic;
    private Vector3 scaleDimensions = new Vector3(0.2f, 0.2f, 0.2f);
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale += scaleDimensions;
       playmusic.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ExitButton(); //No se pone directamente porque tambien se llama al darle click al boton
                      //De lo contrario se buggea y no paran de crecer los botones del menu de pausa
    }

    public void ExitButton()
    {
        transform.localScale -= scaleDimensions;
    }
}
