using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ModuleManager : MonoBehaviour
{
    public ModuleData moduleData;
    public GameManager gameManager;
    public EnclosureData enclosureData;
    public PlayerData playerData;
    public PlayerManager playerManager;
    public GameObject[] modules;
    public event Action<bool, GameManager> delete_module;
    public event Action reset_module_effect_list;
    public event Action<int, int, int> set_module_effect;
    public event Action calculate_player_status;
    public event Action try_set_effect;
    [SerializeField] private Transform canvas;
    [SerializeField] private GameObject tooltipPanel;
    public EnclosureManager enclosureManager;
    private int module_original_id;
    private System.Random random = new System.Random();
    public bool is_battle;
    public Attack attack;
    public int setting_modules;
    public void Initialize(EnclosureManager Manager, Attack attackManager)
    {
        enclosureManager = Manager;
        attack = attackManager;
        module_original_id = 0;
        setting_modules = 0;
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }
    public void StartBattle()
    {
        is_battle = true;
        delete_module?.Invoke(false, gameManager);
    } 
    public void EndBattle()
    {
        is_battle = false;
    }
    public void GenerateRandomModule(bool is_first , int generate_num)
    {
        if(is_first)
        {
            List<int> attackIndices = new List<int>();

        for (int i = 0; i < moduleData.Modules.Count(); i++) // 配列なら .Length に変更
        {
            if (moduleData.Modules[i].moduleType == ModuleType.Attack)
            {
                attackIndices.Add(i);
            }
        }

        // 念のため0件のときのエラー防止
        if (attackIndices.Count > 0)
        {
            int rndIndex = UnityEngine.Random.Range(0, attackIndices.Count);
            int rnd_module_id = attackIndices[rndIndex];
            GenerateModule(rnd_module_id);
        }
        for(int i = 0; i < generate_num - 1; i++)
            {
                int rnd_module_id = random.Next(moduleData.Modules.Count());
                GenerateModule(rnd_module_id);
            }
        }
        else
        {
            for(int i = 0; i < generate_num; i++)
            {
                int rnd_module_id = random.Next(moduleData.Modules.Count());
                GenerateModule(rnd_module_id);
            }
        }
    }
    public void GenerateModule(int module_id)
    {
        if(modules.Count() < moduleData.Modules[module_id].module_model_id)
        {
            Debug.Log("指定されたモジュールの型が存在しません");
        }
        else
        {
            GameObject mono_module = Instantiate(modules[moduleData.Modules[module_id].module_model_id], canvas);
            RectTransform rectTransform = mono_module.GetComponent<RectTransform>();
            Module module = mono_module.GetComponent<Module>();
            if (rectTransform != null)
            {
                mono_module.transform.SetAsLastSibling();
                float r1 = (float)random.NextDouble() * 100; 
                float r2 = (float)random.NextDouble() * 100; 
                rectTransform.anchoredPosition = new Vector2(-250f + r1, -160f + r2);//ここの座標はいい感じにしておく
                rectTransform.localScale = Vector3.one;
            }
            if(module != null)
            {
                module.module_image.sprite = moduleData.Modules[module_id].module_image;
                module.moduleManager = this;
                module.dragLayer = canvas;
                module.moduleData = moduleData;
                module.this_module_original_id = module_original_id;
                delete_module += module.DeleteThisModule;
                reset_module_effect_list += module.ResetEffectList;
                set_module_effect += module.SetEffect;
                try_set_effect += module.TrySetEffect;
                gameManager.start_battle += module.StartBattle;
                gameManager.end_battle += module.EndBattle;
                PlayerModule new_module = new PlayerModule();
                new_module.module_id = module_id;
                new_module.module_type = moduleData.Modules[module_id].moduleType;
                new_module.element_vote = 1;
                switch(new_module.module_type)
                {
                case ModuleType.Attack:
                new_module.module_effect_amount = moduleData.Modules[module_id].attack_power;
                new_module.module_cooltime = moduleData.Modules[module_id].cooltime;
                new_module.module_element = moduleData.Modules[module_id].element;
                break;

                case ModuleType.Heal:
                new_module.module_effect_amount = moduleData.Modules[module_id].heal_amount;
                new_module.module_cooltime = moduleData.Modules[module_id].cooltime;
                break;

                case ModuleType.Defense:
                new_module.module_effect_amount = moduleData.Modules[module_id].defense_power;
                new_module.module_cooltime = moduleData.Modules[module_id].cooltime;
                break;

                case ModuleType.ModuleSupport:
                new_module.module_support_amount = moduleData.Modules[module_id].support_amount;
                break;

                case ModuleType.PlayerSupport:
                new_module.module_support_amount = moduleData.Modules[module_id].support_amount;
                calculate_player_status += module.CalculatePlayerStatus;
                break;

                default:
                Debug.Log("未知のmodule_typeです");
                break;
                }
                module.module = new_module;
                module_original_id ++;
            }
        }
        
    }
    public void AttackFromModule(int module_effect_amount, ElementType module_element, int element_vote)
    {
        switch(module_element)
        {
            case ElementType.Fire:
            attack.AttackToEnemy(module_effect_amount,
            enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
            element_vote, 
            enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element, module_element,
            playerData.player_critical_rate,
            playerData.player_critical_magnification,
            playerData.player_fire_element_magnification);
            break;
            case ElementType.Water:
            attack.AttackToEnemy(module_effect_amount,
        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
        element_vote, 
        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element, module_element,
        playerData.player_critical_rate,
        playerData.player_critical_magnification,
        playerData.player_water_element_magnification);
            break;
            case ElementType.Wind:
            attack.AttackToEnemy(module_effect_amount,
        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
        element_vote, 
        enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element, module_element,
        playerData.player_critical_rate,
        playerData.player_critical_magnification,
        playerData.player_wind_element_magnification);
            break;
            case ElementType.Null:
            attack.AttackToEnemy(module_effect_amount,
            enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_attack,
            element_vote, 
            enclosureData.Enclosures[playerData.player_enclosure_id].enclosure_element, module_element,
            playerData.player_critical_rate,
            playerData.player_critical_magnification,
            1);
            break;
        }
    }
    public void HealFromModule(int module_effect_amount)
    {
        playerData.player_current_hp += module_effect_amount;
        if(playerData.player_current_hp > playerData.player_max_hp)
        {
            playerData.player_current_hp = playerData.player_max_hp;
        }
        gameManager.playerManager.hp_ber_class.UpdateHPBer(playerData.player_current_hp, playerData.player_max_hp);
        gameManager.playerManager.PlayerHealed(module_effect_amount);
        gameManager.uiManager.ShowPlayerStatus(playerData);
    }
    public void DeleteAllModule()
    {
        delete_module?.Invoke(true, gameManager);
    }
    public void CalculatePlayerStatus()
    {
        playerManager.ResetStatus();
        calculate_player_status?.Invoke();
    }
    public void ShowModuleStatus(PlayerModule module)
    {
        if (tooltipPanel != null)
        {
            gameManager.uiManager.SetModuleStatus(module);
            tooltipPanel.SetActive(true);
        }
    }
    public void HideModuleStatus()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }
    public void EffectModule()
    {
        playerManager.ResetStatus();
        reset_module_effect_list?.Invoke();
        try_set_effect?.Invoke();
        calculate_player_status?.Invoke();
    }
    public void SetEffect(List<Vector2Int> effected_module_positions, int module_unique_id, int module_id)
    {
        for(int i = 0; i < effected_module_positions.Count; i++)
        {
            // 1. 該当するマスのインデックスを探す
        int gridIndex = enclosureManager.enclosure_grid_list.FindIndex(v => v.position == effected_module_positions[i]);

        // 2. 筐体外（見つからない = -1）ならスキップ
        if (gridIndex < 0) continue;

        var targetGrid = enclosureManager.enclosure_grid_list[gridIndex];

        // 3. そのマスにモジュールが置かれていなければスキップ
        if (targetGrid.occupy_module_id == null || targetGrid.occupy_module_id.Count == 0) continue;

            // 4. そのマスに置かれているモジュールのユニークID（x）を取り出してイベントを発火
        int effected_module_unique_id = (int)targetGrid.occupy_module_id[0].x;
        Debug.Log($"[SetEffect] 対象マス={effected_module_positions[i]} / 対象ID={effected_module_unique_id} / 付与元ID={module_unique_id} (module_id={module_id})");
        set_module_effect?.Invoke(effected_module_unique_id, module_unique_id, module_id);
        }
    }
}
