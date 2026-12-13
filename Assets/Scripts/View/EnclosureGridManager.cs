using UnityEngine;

public class EnclosureGridManager : MonoBehaviour
{
    public static GameObject EnclosureGrid;
    public static void GenerateEnclosureGrid(Vector2 position)
    {
        GameObject mono_grid = Instantiate(EnclosureGrid, position, Quaternion.identity);
        EnclosureGrid enclosureGrid = mono_grid.GetComponent<EnclosureGrid>();
        if(enclosureGrid != null)
        {
            enclosureGrid.position_this_grid = position;
        }
    }
}
