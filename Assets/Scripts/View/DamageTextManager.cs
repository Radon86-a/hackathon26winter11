using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DamageTextManager : MonoBehaviour
{
    public GameObject damage;
    [SerializeField] private Transform canvas;
    public void GenerateDamageText(Vector2 position, int damage_amount, bool is_critical)
    {
        float r1 = Random.Range(0f, 100f);
        GameObject mono_damage_text = Instantiate(damage, canvas);
        RectTransform rectTransform = mono_damage_text.GetComponent<RectTransform>();
        TextMeshProUGUI damage_text = mono_damage_text.GetComponent<TextMeshProUGUI>();
        if (rectTransform != null)
        {
            mono_damage_text.transform.SetAsLastSibling();
            Vector2 generate_position = new Vector2(position.x - 50f + r1, position.y);
            rectTransform.position = generate_position;
            rectTransform.localScale = Vector3.one;
        }
        if(damage_text != null)
        {
            damage_text.text = damage_amount.ToString();
            if(is_critical)
            {
                damage_text.color = Color.red;
            }
        }
    }
}
