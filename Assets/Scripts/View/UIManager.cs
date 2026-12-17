using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI stage_number_text;
    public Slider progress_ber;
    public TextMeshProUGUI player_hp_text;
    public TextMeshProUGUI player_critical_rate_text;
    public TextMeshProUGUI player_critical_magnification_text;
    public TextMeshProUGUI player_element_text;
    public TextMeshProUGUI player_cooltime_reduction_text;
    public TextMeshProUGUI player_fire_magnfication_text;
    public TextMeshProUGUI player_water_magnification_text;
    public TextMeshProUGUI player_wind_magnification_text;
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
            float amount = (stage_num % 10) * (1.07f - stage_num * 0.01f) + 0.15f;
            progress_ber.value = Mathf.Clamp(amount , 0f, 10f);
        };
    }
    public void ShowPlayerStatus(PlayerData playerData)
    {
        player_hp_text.text = playerData.player_max_hp.ToString();
        player_critical_rate_text.text = playerData.player_critical_rate.ToString();
        player_critical_magnification_text.text = playerData.player_critical_magnification.ToString();
        player_element_text.text = playerData.player_element.ToString();
        player_cooltime_reduction_text.text = playerData.player_module_cooltime_reduction.ToString();
        player_fire_magnfication_text.text = playerData.player_fire_element_magnification.ToString();
        player_water_magnification_text.text = playerData.player_water_element_magnification.ToString();
        player_wind_magnification_text.text = playerData.player_wind_element_magnification.ToString();
    }
}
