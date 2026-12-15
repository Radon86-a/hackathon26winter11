using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ModuleManager : MonoBehaviour
{
    public ModuleData moduleData;
    public GameObject[] modules;
    public event Action<bool> delete_module;
    [SerializeField] private Transform canvas;
    public EnclosureManager enclosureManager;
    private int module_original_id;
    private System.Random random = new System.Random();
    public bool is_battle;
    public void Initialize(EnclosureManager Manager)
    {
        enclosureManager = Manager;
        module_original_id = 0;
    }
    public void StartBattle()
    {
        is_battle = true;
        delete_module?.Invoke(false);
    } 
    public void EndBattle()
    {
        is_battle = false;
    }
    public void GenerateRandomModule(bool is_first)
    {
        if(is_first)
        {
            int rnd_module_id = 0;//ここはモジュールの準備ができ次第、random.Next(moduleData.Modules.Count)にする
            GenerateModule(rnd_module_id);
        }
        else
        {
            int rnd = random.Next(0, 3);//いったん1~3個をランダムに生成するようにする
            for(int i = 0; i <= rnd; i++)
            {
                int rnd_module_id = random.Next(1);//ここはモジュールの準備ができ次第、moduleData.Modules.Count にする
                GenerateModule(rnd_module_id);
            }
        }
        
        
    }
    public void GenerateModule(int module_id)
    {
        if(modules.Count() < moduleData.Modules[module_id].module_model_id)
        {
            Debug.Log("指定されたモジュールの型が存在しません");
        }
        else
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
                module.moduleManager = this;
                module.dragLayer = canvas;
                module.module_id = module_id;
                module.module_type = moduleData.Modules[module_id].moduleType;
                module.this_module_original_id = module_original_id;//各モジュールにいい感じの固有のidを振り分けるようにする
                delete_module += module.DeleteThisModule;
                module_original_id ++;
            }
        }
        
    }
    public void DeleteAllModule()
    {
        delete_module?.Invoke(true);
    }
}
