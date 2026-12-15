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
    public EnemyManager enemyManager;
    public Attack attack;
    public bool is_battling;
    void Awake()
    {
        Debug.Log("ゲームを初期化します");
        enclosureManager = new EnclosureManager();
        enclosureManager.playerData = playerData;
        enclosureManager.enclosureData = enclosureData;
        enclosureManager.playerManager = playerManager;
        attack = new Attack();
        enemyManager.Initialize(attack);
        playerManager.Initialize(attack);
        enclosureGridManager.Initialize(enclosureManager);
        temporaryStorageArea.Initialize(enclosureManager);
        moduleManager.Initialize();
    }
    void Start()
    {
        Debug.Log("初期筐体を生成させます");
        playerData.player_enclosure_id = 0;
        enclosureManager.ChangeEnclosure(0);
        moduleManager.GenerateRandomModule(true);
        enemyManager.GenerateEnemy();
    }
    public void StartBattle()
    {
        playerManager.StartBattle();
        //戦闘が始まったときの処理を書く(例：選ばれなかったモジュールを消す)
    }
    public void EndBattle()
    {
        playerManager.EndBattle();
        //戦闘が終わったときの処理を書く(例：次の敵を抽選する、モジュールを抽選する)
        moduleManager.GenerateRandomModule(false);
    }
}
