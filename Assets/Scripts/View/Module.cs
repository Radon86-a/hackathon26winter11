using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Module : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int module_id;
    public ModuleType module_type;
    public List<Vector2> module_size;
    public int lotation;//mod4を取って右=0上=1左=2下=3で分類する
    public int this_module_original_id;
    public Transform dragLayer;
    [SerializeField] private Image shadowImage;
    public bool is_success_to_put_grid;
    public bool is_putting;
    public Vector2 puting_position;
    private RectTransform rectTransform;
    private Vector3 original_position;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;
    public  ModuleManager moduleManager;
    public PlayerModule module;
    public bool is_battling;
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvas = GetComponentInParent<Canvas>();
        rectTransform = GetComponent<RectTransform>();
        lotation = 0;
        if (dragLayer == null && _canvas != null)
        {
            dragLayer = _canvas.transform;
        }
        is_putting = false;
    }
    void Update()
    {
        if(is_battling)
        {
            module.time -= Time.deltaTime;
            if (shadowImage != null)
            {
                shadowImage.fillAmount = module.time/ module.module_cooltime;
            }
            if(module.time <= 0)
            {
                switch(module.module_type)
                {
                    case ModuleType.Attack:
                    moduleManager.AttackFromModule(module.module_effect_amount, module.module_element);
                    break;

                    case ModuleType.Heal:
                    moduleManager.HealFromModule(module.module_effect_amount);
                    break;

                    case ModuleType.Defense:
                    //ここにバリアの処理を書く
                    break;

                    case ModuleType.Support:
                    break;

                    default:
                    Debug.Log("未知のmodule_typeです");
                    break;
                }
                module.time = module.module_cooltime;
            }
        }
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
    public void ModulePlased(bool is_success, Vector2 position)
    {
        is_success_to_put_grid = is_success;
        if(is_success)
        {
            rectTransform.anchoredPosition = new Vector2(position.x * 30f + 200f, position.y * 30f- 50f);
            is_putting = true;
            puting_position = position;
        }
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
    public void DeleteThisModule(bool is_all)
    {
        if(is_all)
        {
            moduleManager.delete_module -= DeleteThisModule;
            Destroy(this.gameObject);
        }
        else
        {
            if(!is_putting)
            {
                moduleManager.delete_module -= DeleteThisModule;
                Destroy(this.gameObject);
            }
        }
        
    }
}

[Serializable]public struct PlayerModule
{
    public int module_id;
    public int module_original_id;
    public ModuleType module_type;
    public bool is_mono_attack;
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