using Unity.VisualScripting;
using UnityEngine;

public class EnclosureGrid : MonoBehaviour
{
    public Vector2 position;
    void Start()
    {
        var enclsureManager = new EnclsureManager();
        enclsureManager.delete_grid += DeleteThisGrid;
    }

    void DeleteThisGrid()
    {
        Destroy(this.gameObject);
    }
}
