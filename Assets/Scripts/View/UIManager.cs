using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public ModuleData moduleData;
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
    public TextMeshProUGUI module_name;
    public TextMeshProUGUI module_cooltime;
    public TextMeshProUGUI module_amount;
    public TextMeshProUGUI module_type;
    public TextMeshProUGUI module_detail;
    public TextMeshProUGUI module_element;
    public void ShowStageNumber(int stage_num)
    {
        stage_number_text.text = stage_num.ToString() + "階層";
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
        switch(playerData.player_element)
                {
                    case ElementType.Fire:
                    player_element_text.text = "火属性";
                    break;
                    case ElementType.Water:
                    player_element_text.text = "水属性";
                    break;
                    case ElementType.Wind:
                    player_element_text.text = "草属性";
                    break;
                    case ElementType.Null:
                    player_element_text.text = "無属性";
                    break;
                }
        player_cooltime_reduction_text.text = playerData.player_module_cooltime_reduction.ToString();
        player_fire_magnfication_text.text = playerData.player_fire_element_magnification.ToString();
        player_water_magnification_text.text = playerData.player_water_element_magnification.ToString();
        player_wind_magnification_text.text = playerData.player_wind_element_magnification.ToString();
    }
    public void SetModuleStatus(PlayerModule module)
    {
        module_name.text = moduleData.Modules[module.module_id].module_name;
        module_amount.text = module.module_effect_amount.ToString();
        module_detail.text = moduleData.Modules[module.module_id].description;
        switch(module.module_type)
        {
            case ModuleType.Attack:
            module_type.text = "攻撃モジュール";
            module_cooltime.text = module.module_cooltime.ToString();
            switch(module.module_element)
                {
                    case ElementType.Fire:
                    module_element.text = "火属性";
                    break;
                    case ElementType.Water:
                    module_element.text = "水属性";
                    break;
                    case ElementType.Wind:
                    module_element.text = "草属性";
                    break;
                    case ElementType.Null:
                    module_element.text = "無属性";
                    break;
                }
            break;
            case ModuleType.Heal:
            module_type.text = "回復モジュール";
            module_cooltime.text = module.module_cooltime.ToString();
            module_element.text = "-";
            break;
            case ModuleType.ModuleSupport:
            module_type.text = "補助モジュール";
            module_cooltime.text = "-";
            module_element.text = "-";
            break;
            case ModuleType.PlayerSupport:
            module_type.text = "補助モジュール";
            module_cooltime.text = "-";
            module_element.text = "-";
            break;
            default:
            break;
        }
    }
}
