using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EnemyManager : MonoBehaviour
{
    public GameObject enemy_object;
    public EnemyData enemyData;
    [SerializeField] private Transform canvas;
    public void GenetateEnemy(Vector2 position, int enemy_id)
    {
        GameObject mono_enemy = Instantiate(enemy_object, canvas);
        RectTransform rectTransform = mono_enemy.GetComponent<RectTransform>();
        Image image = mono_enemy.GetComponent<Image>();
        Enemy enemy = mono_enemy.GetComponent<Enemy>();
        if (rectTransform != null)
        {
            mono_enemy.transform.SetAsLastSibling();
            rectTransform.anchoredPosition = position;
            rectTransform.localScale = Vector3.one;
        }
        if(image != null)
        {
            image.sprite = enemyData.enemies[enemy_id].enemy_image;
        }
        if(enemy != null)
        {
            enemy.enemy_id = enemy_id;
            enemy.enemy_hp = enemyData.enemies[enemy_id].enemy_hp;
            enemy.enemy_attack = enemyData.enemies[enemy_id].enemy_attack;
            enemy.enemy_element = enemyData.enemies[enemy_id].enemy_element;
            enemy.enemy_element_magnification = enemyData.enemies[enemy_id].enemy_element_magnification;
            enemy.enemy_attack_cooltime = enemyData.enemies[enemy_id].enemy_attack_cooltime;
            enemy.enemy_critical_rate = enemyData.enemies[enemy_id].enemy_critical_rate;
            enemy.enemy_critical_magnification = enemyData.enemies[enemy_id].enemy_critical_magnification;
        }
    }
}
