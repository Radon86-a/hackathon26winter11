using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public event Action delete_all_enemy;
    public GameObject enemy_object;
    public EnemyData enemyData;
    public Attack attack;
    public int hate_enemy;
    public HPBerManager hPBerManager;
    [SerializeField] private Transform canvas;
    public void Initialize(Attack get_attack)
    {
        attack = get_attack;
        delete_all_enemy?.Invoke();
    }
    public void EnemyOnClicked(int enemy_number)
    {
        hate_enemy = enemy_number;
    }
    public void GenerateEnemy(List<int> enemy_ids)
    {
        for(int i = 0; i < enemy_ids.Count; i++)
        {
            Vector2 position = new Vector2();//ここの位置はいい感じに調整する
            GenerateMonoEnemy(position, enemy_ids[i], i);
        }
    }
    public void GenerateMonoEnemy(Vector2 position, int enemy_id, int enemy_number)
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
            enemy.enemy_number = enemy_number;
            enemy.enemy_max_hp = enemyData.enemies[enemy_id].enemy_hp;
            enemy.enemy_attack = enemyData.enemies[enemy_id].enemy_attack;
            enemy.enemy_element = enemyData.enemies[enemy_id].enemy_element;
            enemy.enemy_element_magnification = enemyData.enemies[enemy_id].enemy_element_magnification;
            enemy.enemy_attack_cooltime = enemyData.enemies[enemy_id].enemy_attack_cooltime;
            enemy.enemy_critical_rate = enemyData.enemies[enemy_id].enemy_critical_rate;
            enemy.enemy_critical_magnification = enemyData.enemies[enemy_id].enemy_critical_magnification;
            enemy.Initialize(this, attack, hPBerManager);
        }
    }
}
