using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectonHover : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (EventSystem.current != null)
        {
            // Pehle purane selected button ka color hatane ke liye null karein
            EventSystem.current.SetSelectedGameObject(null);
            // Phir is naye button ko select karein
            EventSystem.current.SetSelectedGameObject(this.gameObject);
        }
    }
}
