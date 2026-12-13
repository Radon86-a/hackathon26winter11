using UnityEngine;

public class ModuleTester : MonoBehaviour
{
    public ModuleManager moduleManager;
    public void OnClicked()
    {
        moduleManager.GenerateModule(0);
    }
}
