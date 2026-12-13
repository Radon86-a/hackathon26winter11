using UnityEngine;
using UnityEngine.EventSystems;

public class TemporaryStorageArea : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.pointerDrag == null) return;

        Module module = eventData.pointerDrag.GetComponent<Module>();
        if (module != null)
        {
            module.is_success_to_put_grid = true;
        }
    }
}
