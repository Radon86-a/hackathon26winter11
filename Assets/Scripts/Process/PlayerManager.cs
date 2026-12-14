using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public ModuleData moduleData;
    public PlayerData playerData;
    public void AddModule(int module_original_id, int module_id, string module_type)
    {
        PlayerModule new_player_module = new PlayerModule();
        new_player_module.module_original_id = module_original_id;
        new_player_module.module_id = module_id;
        new_player_module.module_type = module_type;
        switch(new_player_module.module_type)
        {
            case "Attack":
            new_player_module.module_effect_amount = moduleData.Modules[module_id].attack_power;
            new_player_module.module_cooltime = moduleData.Modules[module_id].cooltime;
            new_player_module.module_element = moduleData.Modules[module_id].element;
            break;

            case "Heal":
            new_player_module.module_effect_amount = moduleData.Modules[module_id].heal_amount;
            new_player_module.module_cooltime = moduleData.Modules[module_id].cooltime;
            break;

            case "Defence":
            new_player_module.module_effect_amount = moduleData.Modules[module_id].defense_power;
            new_player_module.module_cooltime = moduleData.Modules[module_id].cooltime;
            break;

            case "Support":
            new_player_module.module_support_amount = moduleData.Modules[module_id].support_amount;
            break;

            default:
            Debug.Log("未知のmodule_typeです");
            break;
        }
        playerData.player_modules.Add(new_player_module);
    }

    public void DeleteModule(int module_original_id, int module_id, string module_type)
    {}
}
