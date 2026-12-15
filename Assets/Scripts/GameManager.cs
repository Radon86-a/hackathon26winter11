using System;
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
    public GameObject battle_start_button;
    public Attack attack;
    public event Action start_battle;
    public event Action end_battle;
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
        start_battle += playerManager.StartBattle;
        end_battle += playerManager.EndBattle;
        start_battle += moduleManager.StartBattle;
        end_battle += moduleManager.EndBattle;
    }
    void Start()
    {
        Debug.Log("初期筐体を生成させます");
        playerData.player_enclosure_id = 0;
        enclosureManager.ChangeEnclosure(0);
        moduleManager.GenerateRandomModule(true);
        enemyManager.GenerateEnemy();
        battle_start_button.SetActive(true);
    }
    public void StartBattle()
    {
        if(playerData.player_modules.Count == 0)
        {
            Debug.Log("モジュールがセットされていません");
        }else
        {
            start_battle?.Invoke();
            battle_start_button.SetActive(false);
            //戦闘が始まった瞬間の処理を書く(例：選ばれなかったモジュールを消す)
        }
    }
    public void EndBattle()
    {
        end_battle?.Invoke();
        //戦闘が終わったときの処理を書く(例：次の敵を抽選する、モジュールを抽選する)
        moduleManager.GenerateRandomModule(false);
        enemyManager.GenerateEnemy();
        battle_start_button.SetActive(true);
    }
}
