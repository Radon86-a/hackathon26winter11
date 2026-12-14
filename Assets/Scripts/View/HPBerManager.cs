using Unity.Properties;
using UnityEngine;

public class HPBerManager : MonoBehaviour
{
    public GameObject hp_ber;
    [SerializeField] private Transform canvas;
    public GameObject GenerateHPBer(Vector2 position)
    {
        GameObject mono_hp_ber = Instantiate(hp_ber, canvas);
        RectTransform rectTransform = hp_ber.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            hp_ber.transform.SetAsLastSibling();
            rectTransform.anchoredPosition = position;
            rectTransform.localScale = Vector3.one;
        }
        return mono_hp_ber;
    }
}
