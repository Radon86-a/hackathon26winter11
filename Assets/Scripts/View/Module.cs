using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Module : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int module_id;
    public ModuleType module_type;
    public List<Vector2> module_size;
    public int lotation;//mod4を取って右=0上=1左=2下=3で分類する
    public int this_module_original_id;
    public Transform dragLayer;
    public bool is_success_to_put_grid;
    public bool is_putting;
    public Vector2 puting_position;
    private RectTransform rectTransform;
    private Vector3 original_position;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;
    public  ModuleManager moduleManager;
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
