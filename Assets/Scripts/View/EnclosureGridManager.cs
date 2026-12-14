using UnityEngine;

public class EnclosureGridManager : MonoBehaviour
{
    public GameObject enclosure_grid;
    public EnclosureManager enclosureManager;
    [SerializeField] private Transform canvas;
    public void Initialize(EnclosureManager Manager)
    {
        enclosureManager = Manager;
        enclosureManager.generate_enclosure_grid += GenerateEnclosureGrid;
    }
    public void GenerateEnclosureGrid(Vector2 position)
    {
        Vector3 generate_position = new Vector3();
        generate_position.x += position.x * 30 + 200;
        generate_position.y += position.y * 30;
        GameObject mono_grid = Instantiate(enclosure_grid, canvas);
        RectTransform rectTransform = mono_grid.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            mono_grid.transform.SetAsFirstSibling();
            rectTransform.anchoredPosition = new Vector2(position.x * 30f + 200f, position.y * 30f- 50f);
            rectTransform.localScale = Vector3.one;
        }
        EnclosureGrid enclosureGrid = mono_grid.GetComponent<EnclosureGrid>();
        if(enclosureGrid != null)
        {
            enclosureGrid.Initialize(enclosureManager, position);
        }
    }
    void OnDestroy()
    {
        if (enclosureManager != null)
        {
            enclosureManager.generate_enclosure_grid -= GenerateEnclosureGrid;
        }
    }
}
