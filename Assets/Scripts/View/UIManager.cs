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
        stage_number_text.text = "phase:" + stage_num.ToString();
        if (progress_ber == null) return;
        progress_ber.maxValue = Mathf.Max(1f, 10);
        
        switch(stage_num % 10)
        {
            case 0:
            progress_ber.value = Mathf.Clamp(10 ,0f ,10f);
            break;

            case 1:
            progress_ber.value = Mathf.Clamp(1.3f ,0f ,10f);
            break;

            case 2:
            progress_ber.value = Mathf.Clamp(2.3f ,0f ,10f);
            break;

            case 3:
            progress_ber.value = Mathf.Clamp(3.3f ,0f ,10f);
            break;

            case 4:
            progress_ber.value = Mathf.Clamp(4.2f ,0f ,10f);
            break;

            case 5:
            progress_ber.value = Mathf.Clamp(5.2f ,0f ,10f);
            break;

            case 6:
            progress_ber.value = Mathf.Clamp(6.1f ,0f ,10f);
            break;

            case 7:
            progress_ber.value = Mathf.Clamp(7.1f ,0f ,10f);
            break;

            case 8:
            progress_ber.value = Mathf.Clamp(8 ,0f ,10f);
            break;

            case 9:
            progress_ber.value = Mathf.Clamp(9 ,0f ,10f);
            break;

        }
    }
    public void ShowPlayerStatus(PlayerData playerData)
    {
        player_hp_text.text = playerData.player_current_hp.ToString() + " / "+ playerData.player_max_hp.ToString();
        player_critical_rate_text.text = playerData.player_critical_rate.ToString();
        player_critical_magnification_text.text = playerData.player_critical_magnification.ToString();
        player_element_text.text = playerData.player_element.ToString();
        player_cooltime_reduction_text.text = playerData.player_module_cooltime_reduction.ToString();
        player_fire_magnfication_text.text = playerData.player_fire_element_magnification.ToString();
        player_water_magnification_text.text = playerData.player_water_element_magnification.ToString();
        player_wind_magnification_text.text = playerData.player_wind_element_magnification.ToString();
    }
    public void SetModuleStatus(PlayerModule playerModule)
    {}
}
