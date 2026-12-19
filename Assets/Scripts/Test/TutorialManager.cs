using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEditor.SceneManagement;

public class TutorialManager : MonoBehaviour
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
    public UIManager uiManager;
    public GameObject result;
    public Attack attack;
    public event Action start_battle;
    public event Action end_battle;
    public int stage_num;
    public int next_boss_id;
    void Awake()
    {
        InitializeGame();
        playerManager.player_killed += EndGame;
    }
    public void InitializeGame()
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
        moduleManager.Initialize(enclosureManager, attack);
        start_battle += moduleManager.StartBattle;
        end_battle += moduleManager.EndBattle;
        enclosureManager.Initialize();
        stage_num = 1; 
        uiManager.ShowStageNumber(stage_num);
        result.SetActive(false);
        moduleManager.DeleteAllModule();

        Debug.Log("初期筐体を生成させます");
        playerData.player_enclosure_id = 0;
        enclosureManager.ChangeEnclosure(0);
        moduleManager.GenerateModule(1);
        enemyManager.enemies_number = new List<int>();
        enemyManager.enemies_number.Add(0);
        enemyManager.GenerateMonoEnemy(new Vector2(250,150),0,0,1);
        battle_start_button.SetActive(true);
        uiManager.ShowPlayerStatus(playerData);
    }
    public void StartBattle()
    {
        if(moduleManager.setting_modules == 0)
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
        stage_num ++;
        if(stage_num % 10 == 0)
        {
            enemyManager.GenerateBoss(next_boss_id, stage_num);
        }
        else
        {
            if(stage_num % 10 == 1)
            {
                next_boss_id = enemyManager.LotteryBoss();
            }
            
        }
        uiManager.ShowStageNumber(stage_num);
        end_battle?.Invoke();
        //戦闘が終わったときの処理を書く(例：次の敵を抽選する、モジュールを抽選する)
        switch(stage_num)
        {
            case 2:
            moduleManager.GenerateModule(1);
            enemyManager.GenerateEnemy(stage_num);
            battle_start_button.SetActive(true);
            break;
        }
    }
    public void EndGame()
    {
        end_battle?.Invoke();
        result.SetActive(true);
        result.transform.SetAsLastSibling();
    }
    public void RestartButtonClicked()
    {
        enclosureManager.DeleteAllEnclosureGrid();
        InitializeGame();
    }

    public void BackToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }



}
