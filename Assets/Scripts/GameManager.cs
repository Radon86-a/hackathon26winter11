using UnityEngine;

public class GameManager : MonoBehaviour
{
    public EnclosureData enclosureData;
    public EnclosureManager enclosureManager;
    public EnclosureGridManager enclosureGridManager;
    void Awake()
    {
        Debug.Log("ゲームを初期化します");
        enclosureManager = new EnclosureManager();
        enclosureGridManager.Initialize(enclosureManager);
    }
    void Start()
    {
        Debug.Log("初期筐体を生成させます");
        enclosureManager.ChangeEnclosure(enclosureData.Enclosures[0].positions);
    }
}
