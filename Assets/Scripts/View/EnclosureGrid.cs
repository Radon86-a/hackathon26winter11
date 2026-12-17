using System.Reflection.Metadata;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnclosureGrid : MonoBehaviour, IDropHandler
{
    public Vector2Int position_this_grid;
    public EnclosureManager enclosureManager;
    public void Initialize(EnclosureManager Manager, Vector2Int position)
    {
        enclosureManager = Manager;
        enclosureManager.delete_grid += DeleteThisGrid;
        position_this_grid = position;
    }

    void DeleteThisGrid()
    {
        if(enclosureManager != null)
        {
            enclosureManager.delete_grid -= DeleteThisGrid;
        }
        Destroy(this.gameObject);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.pointerDrag == null) return;

        Module module = eventData.pointerDrag.GetComponent<Module>();
        if (module != null)
        {
            enclosureManager.DroppedModule(module, position_this_grid);
        }
    }
}
