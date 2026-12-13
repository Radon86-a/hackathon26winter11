using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Module : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int module_id;
    public List<Vector2> module_size;
    private RectTransform rectTransform;
    private Vector3 original_position;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        original_position = rectTransform.position;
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
