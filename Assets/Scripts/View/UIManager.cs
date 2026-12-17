using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI stage_number_text;
    public Slider progress_ber;
    public void ShowStageNumber(int stage_num)
    {
        stage_number_text.text = stage_num.ToString();
        if (progress_ber == null) return;
        progress_ber.maxValue = Mathf.Max(1f, 10);
        if(stage_num % 10 == 0)
        {
            progress_ber.value = Mathf.Clamp(10, 0f, 10);
        }else
        {
            float amount = (stage_num % 10) * (1.08f - 0.01f * (stage_num % 10f));
            progress_ber.value = Mathf.Clamp(amount , 0f, 10f);
        };
    }
}
