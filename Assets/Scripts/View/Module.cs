using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Module : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int module_id;
    public List<Vector2> module_size;
    public int lotation;//mod4を取って右=0上=1左=2下=3で分類する
    private RectTransform rectTransform;
    private Vector3 original_position;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        lotation = 0;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        original_position = rectTransform.position;
    }
    public void ModulePlased(bool is_success, Vector2 position)
    {
        if(is_success)
        {
            rectTransform.position = position;
        }
        else
        {
            rectTransform.position = original_position;
        }
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        // 左クリック（またはタッチ）でのドラッグ中だけ呼ばれる
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        // セル上で配置されなかった場合の元の場所へ戻す処理を書く
        // 配置されなかった場合はoriginal_positionに返す
    }
}
