using UnityEngine;
using UnityEngine.EventSystems;

public class TemporaryStorageArea : MonoBehaviour, IDropHandler
{
    public EnclosureManager enclosureManager;
    public ModuleManager moduleManager;
    public void Initialize(EnclosureManager Manager)
    {
        enclosureManager = Manager;
    }
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.pointerDrag == null) return;

        Module module = eventData.pointerDrag.GetComponent<Module>();
        if (module != null)
        {
            module.is_success_to_put_grid = true;
            if(module.is_putting)
            {
                module.is_putting = false;
                moduleManager.setting_modules --;
                enclosureManager.RemoveModule(module, module.puting_position, module.module_size);
                moduleManager.EffectModule();
                moduleManager.CalculatePlayerStatus();
            }
        }
    }
}
