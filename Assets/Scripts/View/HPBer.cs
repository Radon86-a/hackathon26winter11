using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HPBer : MonoBehaviour
{
    [SerializeField] private Slider hpSlider;
    public void UpdateHPBer(int currentHP, int maxHP)
    {
        if (hpSlider == null) return;
        hpSlider.maxValue = Mathf.Max(1f, maxHP);
        hpSlider.value = Mathf.Clamp(currentHP, 0f, maxHP);
    }
    public void DeleteThisHpBer()
    {
        Destroy(this.gameObject);
    }
}
