using Unity.Properties;
using UnityEngine;

public class HPBerManager : MonoBehaviour
{
    public GameObject hp_ber;
    [SerializeField] private Transform canvas;
    public GameObject GenerateHPBer(Vector2 position)
    {
        GameObject mono_hp_ber = Instantiate(hp_ber, canvas);
        RectTransform rectTransform = mono_hp_ber.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            mono_hp_ber.transform.SetAsLastSibling();
            rectTransform.position = position;
            rectTransform.localScale = Vector3.one;
        }
        return mono_hp_ber;
    }
}
