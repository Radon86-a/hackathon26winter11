using System.Reflection.Metadata;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnclosureGrid : MonoBehaviour
{
    public Vector2 position_this_grid;
    public EnclosureManager enclosureManager;
    void Start()
    {
        enclosureManager = new EnclosureManager();
        enclosureManager.delete_grid += DeleteThisGrid;
    }

    void DeleteThisGrid()
    {
        Destroy(this.gameObject);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.pointerDrag == null) return;

        Module module = eventData.pointerDrag.GetComponent<Module>();
        int module_id = module.module_id;
        if (module != null)
        {
            enclosureManager.DroppedModule(module_id, position_this_grid);
        }
    }
}
