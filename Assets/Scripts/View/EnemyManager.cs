using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;

public class EnemyManager : MonoBehaviour
{
    public event Action delete_all_enemy;
    public GameObject enemy_object;
    public EnemyData enemyData;
    public BossData bossData;
    public Attack attack;
    public GameManager gameManager;
    public int hate_enemy;
    public int boss_id;
    public HPBerManager hPBerManager;
    [SerializeField] private Transform canvas;
    private bool is_battling;
    private System.Random random = new System.Random();
    public List<int> enemies_number;
    public void Initialize(Attack get_attack)
    {
        attack = get_attack;
        delete_all_enemy?.Invoke();
        gameManager.start_battle += StartBattle;
        is_battling = false;
    }
    public void StartBattle()
    {
        is_battling = true;
    }
    void Update()
    {
        if(is_battling)
        {
            if(enemies_number.Count == 0)
            {
                //敵が全滅したことによる戦闘終了処理
                is_battling = false;
                gameManager.EndBattle();
                return;
            }
            if(!enemies_number.Contains(hate_enemy))
            {
                int rnd = random.Next(enemies_number.Count -1);
                hate_enemy = enemies_number[rnd];
            }
        }
    }
    public void EnemyOnClicked(int enemy_number)
    {
        hate_enemy = enemy_number;
    }
    public void GenerateEnemy(int stage_num)
    {
        delete_all_enemy?.Invoke();
        enemies_number = new List<int>();
        int rnd = random.Next(1, 4);//いったん1~3体を一様ランダムに生成するようにする
        Debug.Log(rnd + "体の敵を生成します");
        for(int i = 0; i < rnd; i++)
        {
            int random_enemy_id = random.Next(enemyData.enemies.Count());
            Vector2 position = new Vector2();//ここの位置はいい感じに調整する
            enemies_number.Add(i);
            switch(rnd)
            {
            case 1:
            position.x = 200;
            position.y = 100;
            GenerateMonoEnemy(position, random_enemy_id, i, stage_num);
            break;
            case 2:
            position.x = 150 + 100 * i;
            position.y = 100;
            GenerateMonoEnemy(position, random_enemy_id, i, stage_num);
            break;
            case 3:
            position.x = 100 + 100 * i;
            position.y = 100;
            GenerateMonoEnemy(position, random_enemy_id, i, stage_num);
            break;
            default:
            Debug.Log("異常な数の敵を生成しようとしています");
            break;
            }
        }
    }
    public void GenerateMonoEnemy(Vector2 position, int enemy_id, int enemy_number, int stage_num)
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
            enemy.is_boss = false;
            enemy.enemy_id = enemy_id;
            enemy.enemy_number = enemy_number;
            float enemy_max_hp_f = enemyData.enemies[enemy_id].enemy_hp * (1 + 0.5f * (stage_num -1));
            enemy.enemy_max_hp = (int)enemy_max_hp_f;
            enemy.enemy_current_hp = enemy.enemy_max_hp;
            float enemy_attack_f = enemyData.enemies[enemy_id].enemy_attack * (1 + 0.5f * (stage_num -1));
            enemy.enemy_attack = (int)enemy_attack_f;
            enemy.enemy_element = enemyData.enemies[enemy_id].enemy_element;
            enemy.enemy_element_magnification = enemyData.enemies[enemy_id].enemy_element_magnification;
            enemy.enemy_attack_cooltime = enemyData.enemies[enemy_id].enemy_attack_cooltime;
            enemy.enemy_critical_rate = enemyData.enemies[enemy_id].enemy_critical_rate;
            enemy.enemy_critical_magnification = enemyData.enemies[enemy_id].enemy_critical_magnification;
            enemy.Initialize(this, gameManager, attack, hPBerManager);
        }
    }
    public int LotteryBoss()
    {
        boss_id = random.Next(bossData.bosses.Count());
        return boss_id;
    }
    public void GenerateBoss(int boss_id, int stage_num)
    {
        GameObject mono_enemy = Instantiate(enemy_object, canvas);
        RectTransform rectTransform = mono_enemy.GetComponent<RectTransform>();
        Image image = mono_enemy.GetComponent<Image>();
        Enemy enemy = mono_enemy.GetComponent<Enemy>();
        if (rectTransform != null)
        {
            mono_enemy.transform.SetAsLastSibling();
            Vector2 position = new Vector2();
            position.x = 200;
            position.y = 100;
            rectTransform.anchoredPosition = position;
            rectTransform.localScale = Vector3.one;
        }
        if(image != null)
        {
            image.sprite = bossData.bosses[boss_id].enemy_image;
        }
        if(enemy != null)
        {
            enemy.is_boss = true;
            enemy.enemy_id = boss_id;
            enemy.enemy_number = 1;
            float enemy_max_hp_f = bossData.bosses[boss_id].enemy_hp * (1 + 0.5f * (stage_num -1));
            enemy.enemy_max_hp = (int)enemy_max_hp_f;
            enemy.enemy_current_hp = enemy.enemy_max_hp;
            float enemy_attack_f = bossData.bosses[boss_id].enemy_attack * (1 + 0.5f * (stage_num -1));
            enemy.enemy_attack = (int)enemy_attack_f;
            enemy.enemy_element = bossData.bosses[boss_id].enemy_element;
            enemy.enemy_element_magnification = bossData.bosses[boss_id].enemy_element_magnification;
            enemy.enemy_attack_cooltime = bossData.bosses[boss_id].enemy_attack_cooltime;
            enemy.enemy_critical_rate = bossData.bosses[boss_id].enemy_critical_rate;
            enemy.enemy_critical_magnification = bossData.bosses[boss_id].enemy_critical_magnification;
            enemy.Initialize(this, gameManager, attack, hPBerManager);
        }
    }
}
