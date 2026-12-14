using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerData playerData;
    public PlayerManager playerManager;
    public EnclosureData enclosureData;
    public ModuleData moduleData;
    public EnclosureManager enclosureManager;
    public EnclosureGridManager enclosureGridManager;
    public TemporaryStorageArea temporaryStorageArea;
    public ModuleManager moduleManager;
    public bool is_battling;
    void Awake()
    {
        Debug.Log("ゲームを初期化します");
        enclosureManager = new EnclosureManager();
        enclosureManager.playerData = playerData;
        enclosureManager.enclosureData = enclosureData;
        enclosureManager.playerManager = playerManager;
        enclosureGridManager.Initialize(enclosureManager);
        temporaryStorageArea.Initialize(enclosureManager);
        playerManager.Initialize();
        moduleManager.Initialize();
    }
    void Start()
    {
        Debug.Log("初期筐体を生成させます");
        playerData.player_enclosure_id = 0;
        enclosureManager.ChangeEnclosure(0);
    }
    public void StartGame()
    {
        playerManager.StartBattle();
    }
    public void EndBattle()
    {
        playerManager.EndBattle();
    }
}
