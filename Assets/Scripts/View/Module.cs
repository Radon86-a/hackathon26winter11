using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using System.Linq;
using System.Data.Common;

public class Module : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public List<Vector2Int> module_size;
    public List<Vector2Int> module_past_size;
    public int this_module_original_id;
    public Transform dragLayer;
    [SerializeField] private Image shadow_image;
    public Image module_image;
    public bool is_success_to_put_grid;
    public bool is_putting;
    public Vector2Int puting_position;
    private RectTransform rectTransform;
    private Vector3 original_position;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;
    public  ModuleManager moduleManager;
    public PlayerModule module;
    public ModuleData moduleData;
    public bool is_battling;
    private List<Vector2Int> effect_list;
    [SerializeField] private float rotateAngle = 90f; // 1回のダブルクリックで回転する角度（度数）
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvas = GetComponentInParent<Canvas>();
        rectTransform = GetComponent<RectTransform>();
        if (dragLayer == null && _canvas != null)
        {
            dragLayer = _canvas.transform;
        }
        is_putting = false;
        shadow_image.fillAmount = 0f;
    }
    void Update()
    {
        if(is_battling)
        {
            module.time -= Time.deltaTime;
            if (shadow_image != null)
            {
                shadow_image.fillAmount = module.time/ module.module_cooltime;
            }
            if(module.time <= 0)
            {
                switch(module.module_type)
                {
                    case ModuleType.Attack:
                    Debug.Log(module.is_all_attack);
                    moduleManager.AttackFromModule(module.module_effect_amount, module.module_element, module.element_vote, module.is_all_attack);
                    SEManager.Instance?.AttackSE();
                    if (SEManager.Instance == null)
                    {
                        Debug.LogWarning("SEManager.Instance が null");
                    }
                    else
                    {
                        Debug.Log("Attack 呼び出し成功");
                        SEManager.Instance.AttackSE();
                    }

                    break;

                    case ModuleType.Heal:
                    SEManager.Instance?.HealSE();
                    moduleManager.HealFromModule(module.module_effect_amount);
                    break;

                    case ModuleType.ModuleSupport:
                    break;

                    case ModuleType.PlayerSupport:
                    break;

                    default:
                    Debug.Log("未知のmodule_typeです");
                    break;
                }
                module.time = module.module_cooltime;
            }
        }
    }
    public void StartBattle()
    {
        is_battling = true;
        module.time = module.module_cooltime;
    }
    public void EndBattle()
    {
        is_battling = false;
        shadow_image.fillAmount = 0f;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if(moduleManager.is_battle)return;
        if (eventData.button != PointerEventData.InputButton.Left) return;
        original_position = rectTransform.position;
        is_success_to_put_grid = false;
        if (dragLayer != null)
        {
            transform.SetParent(dragLayer, true);
            transform.SetAsLastSibling();
        }
        _canvasGroup.blocksRaycasts = false;
    }
    public void ModulePlased(bool is_success, Vector2Int position)
    {
        is_success_to_put_grid = is_success;
        if(is_success)
        {
            rectTransform.anchoredPosition = new Vector2(position.x * 40f + 200f, position.y * 40f- 100f);
            if (!is_putting) { moduleManager.setting_modules++; }
            is_putting = true;
            puting_position = position;
        }
        if(module.module_type == ModuleType.PlayerSupport)
        {
            moduleManager.CalculatePlayerStatus();
        }
        moduleManager.EffectModule();
    }
    public void OnDrag(PointerEventData eventData)
    {
        if(moduleManager.is_battle)return;
        if (eventData.button != PointerEventData.InputButton.Left) return;
        // 左クリック（またはタッチ）でのドラッグ中だけ呼ばれる
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(moduleManager.is_battle)return;
        if (eventData.button != PointerEventData.InputButton.Left) return;
        _canvasGroup.blocksRaycasts = true;
        if(!is_success_to_put_grid)
        {
            rectTransform.position = original_position;
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // 左クリック、かつクリック回数が2回（ダブルクリック）のとき
        if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount == 2)
        {
            Rotate();
        }
    }
    public void OnPointerEnter(PointerEventData eventData)// カーソルが Image の上に入ったときに自動で呼ばれる
    {
        moduleManager.ShowModuleStatus(module);
    }
    public void OnPointerExit(PointerEventData eventData)// カーソルが Image から離れたときに自動で呼ばれる
    {
        moduleManager.HideModuleStatus();
    }

    private void Rotate()
    {
        // Z軸を基準に回転（時計回りに回す場合はマイナスをつける）
        module_past_size = new List<Vector2Int>(module_size);
        rectTransform.Rotate(0f, 0f, -rotateAngle);
        for (int i = 0; i < module_size.Count; i++)
        {
            Vector2Int p = module_size[i];
            module_size[i] = new Vector2Int(p.y, -p.x);
        }
        if (!is_putting) return;
        moduleManager.enclosureManager.RotatedModule(this, puting_position);
    }
    public void DeleteThisModule(bool is_all, GameManager gameManager)
    {
        if(is_all)
        {
            moduleManager.delete_module -= DeleteThisModule;
            moduleManager.reset_module_effect_list -= ResetEffectList;
            moduleManager.set_module_effect -= SetEffect;
            moduleManager.try_set_effect -= TrySetEffect;
            moduleManager.calculate_player_status -= CalculatePlayerStatus;
            moduleManager.gameManager.start_battle -= StartBattle;
            moduleManager.gameManager.end_battle -= EndBattle;
            gameManager.start_battle -= StartBattle;
            gameManager.end_battle -= EndBattle;
            Destroy(this.gameObject);
        }
        if(!is_putting)
        {
            moduleManager.delete_module -= DeleteThisModule;
            moduleManager.reset_module_effect_list -= ResetEffectList;
            moduleManager.set_module_effect -= SetEffect;
            moduleManager.try_set_effect -= TrySetEffect;
            moduleManager.calculate_player_status -= CalculatePlayerStatus;
            moduleManager.gameManager.start_battle -= StartBattle;
            moduleManager.gameManager.end_battle -= EndBattle;
            gameManager.start_battle -= StartBattle;
            gameManager.end_battle -= EndBattle;
            Destroy(this.gameObject);
        }
        
    }
    public void ResetEffectList()
    {
        effect_list = new List<Vector2Int>();
        PlayerModule new_module = new PlayerModule();
        new_module.module_id = module.module_id;
        new_module.module_type = moduleData.Modules[module.module_id].moduleType;
        new_module.element_vote = 1;
        switch(new_module.module_type)
        {
            case ModuleType.Attack:
            new_module.is_all_attack = moduleData.Modules[module.module_id].is_all_attack;
            new_module.module_effect_amount = moduleData.Modules[module.module_id].attack_power;
            new_module.module_cooltime = moduleData.Modules[module.module_id].cooltime;
            new_module.module_element = moduleData.Modules[module.module_id].element;
            break;

            case ModuleType.Heal:
            new_module.module_effect_amount = moduleData.Modules[module.module_id].heal_amount;
            new_module.module_cooltime = moduleData.Modules[module.module_id].cooltime;
            break;

            case ModuleType.ModuleSupport:
            new_module.module_support_amount = moduleData.Modules[module.module_id].support_amount;
            break;

            case ModuleType.PlayerSupport:
            new_module.module_support_amount = moduleData.Modules[module.module_id].support_amount;
            break;

            default:
            Debug.Log("未知のmodule_typeです");
            break;
        }
        module = new_module;
    }
    public void TrySetEffect()
    {
        if (!is_putting) return;
        List<Vector2Int> effected_module_positions = new List<Vector2Int>(moduleData.Modules[module.module_id].support_positions);
        for(int i = 0; i < effected_module_positions.Count; i++)
        {
            Vector2Int position_in_enclosure = new Vector2Int(effected_module_positions[i].x, effected_module_positions[i].y);
            effected_module_positions[i] = position_in_enclosure + puting_position;
        }
        moduleManager.SetEffect(effected_module_positions, this_module_original_id, module.module_id);
    }
    public void SetEffect(int effected_module_unique_id, int module_unique_id, int module_id)
    {
        if(effected_module_unique_id == this_module_original_id)
        {
            Vector2Int effect_module = new Vector2Int(module_unique_id, module_id);
            if(!effect_list.Contains(effect_module))
            {
                effect_list.Add(effect_module);
            }
            moduleManager.enclosureManager.ResetEnclosureStatus();
            CalculateEffect();
        }
    }
    public void RevertRotation()
    {
        if (module_past_size != null && module_past_size.Count > 0)
        {
            module_size = new List<Vector2Int>(module_past_size);
        }
        rectTransform.Rotate(0f, 0f, rotateAngle); // 時計回りの逆で戻す
    }
    public void CalculatePlayerStatus()
    {
        moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
        if(!is_putting) return;
        switch(moduleData.Modules[module.module_id].player_support_object)
        {
            case PlayerSupportObject.HP:
            moduleManager.playerData.player_max_hp += (int)moduleData.Modules[module.module_id].support_amount;
            moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
            moduleManager.playerManager.hp_ber_class.UpdateHPBer(moduleManager.playerData.player_current_hp, moduleManager.playerData.player_max_hp);
            break;
            case PlayerSupportObject.CriticalRate:
            moduleManager.playerData.player_critical_rate += (int)moduleData.Modules[module.module_id].support_amount;
            moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
            break;
            case PlayerSupportObject.CriticalMagnification:
            moduleManager.playerData.player_critical_magnification = moduleManager.playerData.player_critical_magnification *moduleData.Modules[module.module_id].support_amount;
            moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
            break;
            case PlayerSupportObject.CooltimeReduction:
            moduleManager.playerData.player_module_cooltime_reduction = moduleManager.playerData.player_module_cooltime_reduction *moduleData.Modules[module.module_id].support_amount;
            moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
            break;
            case PlayerSupportObject.FireElementMagnification:
            moduleManager.playerData.player_fire_element_magnification = moduleManager.playerData.player_fire_element_magnification *moduleData.Modules[module.module_id].support_amount;
            moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
            break;
            case PlayerSupportObject.WaterElementMagnification:
            moduleManager.playerData.player_water_element_magnification = moduleManager.playerData.player_water_element_magnification *moduleData.Modules[module.module_id].support_amount;
            moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
            break;
            case PlayerSupportObject.WindElementMagnification:
            moduleManager.playerData.player_wind_element_magnification = moduleManager.playerData.player_wind_element_magnification *moduleData.Modules[module.module_id].support_amount;
            moduleManager.gameManager.uiManager.ShowPlayerStatus(moduleManager.playerData);
            break;
            default:
            Debug.Log("未知のModuleSupportObjectです");
            break;
        }
    }
    public void CalculateEffect()
    {
        module.fire_element_vote = 0;
        module.water_element_vote = 0;
        module.wind_element_vote = 0;
        for(int i = 0; i < effect_list.Count; i++)
        {
         switch(moduleData.Modules[effect_list[i].y].module_support_object)
        {
            case ModuleSupportObject.Cooltime:
            module.module_cooltime = module.module_cooltime *moduleData.Modules[effect_list[i].y].support_amount;
            break;
            case ModuleSupportObject.EffectAmount:
            float effect_amount_f = module.module_effect_amount *moduleData.Modules[effect_list[i].y].support_amount;
            module.module_effect_amount = (int)effect_amount_f;
            break;
            case ModuleSupportObject.AddElement:
            switch(moduleData.Modules[effect_list[i].y].vote_element)
            {
                case ElementType.Fire:
                module.fire_element_vote += moduleData.Modules[effect_list[i].y].element_vote_amount;
                break;
                case ElementType.Water:
                module.water_element_vote += moduleData.Modules[effect_list[i].y].element_vote_amount;
                break;
                case ElementType.Wind:
                module.wind_element_vote += moduleData.Modules[effect_list[i].y].element_vote_amount;
                break;
                default:
                Debug.Log("投票できない属性です");
                break;
            }
            break;
            default:
            Debug.Log("未知のModuleSupportObjectです");
            break;
        }
        }
        //属性投票システムの計算
        List<int> votes = new List<int> {module.fire_element_vote, module.water_element_vote, module.wind_element_vote};
        int maxValue = votes.Max();
        List<int> allMaxValues = votes.Where(x => x == maxValue).ToList();
        switch(allMaxValues.Count)
        {
            case 1:
            if(module.fire_element_vote == maxValue)
            {
                module.module_element = ElementType.Fire;
                votes.Sort();
                int nextmaxValue = votes[1];
                module.element_vote = maxValue - nextmaxValue;
            }else if(module.water_element_vote == maxValue)
            {
                module.module_element = ElementType.Water;
                votes.Sort();
                int nextmaxValue = votes[1];
                module.element_vote = maxValue - nextmaxValue;
            }
            else if(module.wind_element_vote == maxValue)
            {
                module.module_element = ElementType.Wind;
                votes.Sort();
                int nextmaxValue = votes[1];
                module.element_vote = maxValue - nextmaxValue;
            }
            break;
            case 2:
            module.element_vote = maxValue * 2;
            module.module_element = ElementType.Null;
            break;
            case 3:
            if(maxValue == 0)
            {
                module.element_vote = 1;
                module.module_element = ElementType.Null;
            }else
            {
                module.element_vote = maxValue * 3;
                module.module_element = ElementType.Null;
            }
            break;
            default:
            Debug.Log("異常な数の属性です");
            break;
        }
    }
}

[Serializable]public struct PlayerModule
{
    public int module_id;
    public ModuleType module_type;
    public bool is_all_attack;
    public int module_effect_amount;
    public float module_support_amount;
    public float module_cooltime;
    public float time;
    public ElementType module_element;
    public int water_element_vote;//入った票の数をここに入れる
    public int fire_element_vote;
    public int wind_element_vote;
    public int element_vote;//属性投票システムの結果を入れる
}