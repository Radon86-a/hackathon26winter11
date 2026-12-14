using System;
using UnityEngine;
using UnityEngine.UI;

public class ModuleManager : MonoBehaviour
{
    public ModuleData moduleData;
    public GameObject[] modules;
    public event Action delete_module;
    [SerializeField] private Transform canvas;
    private int module_original_id;
    public void Initialize()
    {
        module_original_id = 0;
    }
    public void GenerateModule(int module_id)
    {
        GameObject mono_module = Instantiate(modules[moduleData.Modules[module_id].module_model_id], canvas);
        RectTransform rectTransform = mono_module.GetComponent<RectTransform>();
        Image image = mono_module.GetComponent<Image>();
        Module module = mono_module.GetComponent<Module>();
        if (rectTransform != null)
        {
            mono_module.transform.SetAsLastSibling();
            rectTransform.anchoredPosition = new Vector2(-200f, -30f);//ここの座標はいい感じにしておく
            rectTransform.localScale = Vector3.one;
        }
        if(image != null)
        {
            image.sprite = moduleData.Modules[module_id].module_image;
        }
        if(module != null)
        {
            module.dragLayer = canvas;
            module.module_id = module_id;
            module.module_type = moduleData.Modules[module_id].moduleType;
            module.this_module_original_id = module_original_id;//各モジュールにいい感じの固有のidを振り分けるようにする
            module_original_id ++;
        }
    }
    public void DeleteModule()
    {
        delete_module?.Invoke();
    }
}
