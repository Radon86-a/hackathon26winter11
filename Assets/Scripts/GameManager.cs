using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using System.Linq;
using Unity.VisualScripting;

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
    public UIManager uiManager;
    public GameObject result;
    public Attack attack;
    public event Action start_battle;
    public event Action end_battle;
    public int stage_num;
    public int next_boss_id;
    public int enemy_num;
    [SerializeField] private TMP_InputField inputField;

    // ボタンのOnClickやInputFieldのOnEndEditから呼ぶ
    public int GetIntValue()
    {
        if (int.TryParse(inputField.text, out int value))
        {
            Debug.Log($"取得した整数: {value}");
            return value;
        }
        else
        {
            Debug.LogWarning("未入力、または整数に変換できない値です");
            return -1;
        }
    }
    private void OnEndEdit(string text)
    {
        Debug.Log($"入力完了: {text}");
        int get_num = GetIntValue();
        if(0 <= get_num && get_num < moduleData.Modules.Count())
        {
            moduleManager.GenerateModule(get_num);
        }
        inputField.gameObject.SetActive(false);
    }
    void Awake()
    {
        InitializeGame();
        playerManager.player_killed += EndGame;
        inputField.onEndEdit.AddListener(OnEndEdit);
        inputField.gameObject.SetActive(false);
    }
    void Update()
    {
        if(Keyboard.current.pKey.wasPressedThisFrame && Keyboard.current.pKey.wasPressedThisFrame)
        {
            inputField.gameObject.SetActive(true);
        }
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
        moduleManager.GenerateRandomModule(true, 3);
        enemyManager.GenerateEnemy(stage_num);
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
            if(playerData.player_current_hp > playerData.player_max_hp)
            {
                playerData.player_current_hp = playerData.player_max_hp;
            }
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
            enemyManager.GenerateEnemy(stage_num);
        }
        uiManager.ShowStageNumber(stage_num);
        end_battle?.Invoke();
        //戦闘が終わったときの処理を書く(例：次の敵を抽選する、モジュールを抽選する)
        moduleManager.GenerateRandomModule(false, enemy_num);
        battle_start_button.SetActive(true);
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
    private void OnDestroy()
    {
        inputField.onEndEdit.RemoveListener(OnEndEdit);
    }
}
