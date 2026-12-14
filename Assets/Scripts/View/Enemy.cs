using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemy_id;
    public int enemy_number;
    public int enemy_max_hp;
    public int enemy_current_hp;
    public int enemy_attack;
    public ElementType enemy_element;
    public float enemy_element_magnification;
    public float enemy_attack_cooltime;
    public float timer;
    public float enemy_critical_rate;
    public float enemy_critical_magnification;
    public EnemyManager enemyManager;
    public Attack attack;
    public GameObject hp_ber;
    public HPBer hp_ber_class;
    void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            //攻撃のコードをここに書く
            timer = enemy_attack_cooltime;
        }
        if(enemy_current_hp <= 0)
        {
            KilledEnemy();
        }
    }
    public void Initialize(EnemyManager Manager, Attack get_attack, HPBerManager hPBerManager)
    {
        enemyManager = Manager;
        enemyManager.delete_all_enemy += KilledEnemy;
        attack = get_attack;
        attack.attacked_to_enemy += DamagedThisEnemy;
        Vector2 generate_position = new Vector2();
        RectTransform rectTransform = GetComponent<RectTransform>();
        generate_position.x = rectTransform.anchoredPosition.x;
        generate_position.y = rectTransform.anchoredPosition.y- 60f;
        hp_ber = hPBerManager.GenerateHPBer(generate_position);
        hp_ber_class = hp_ber.GetComponent<HPBer>();
        hp_ber_class.UpdateHPBer(enemy_current_hp, enemy_max_hp);
    }
    void KilledEnemy()
    {
        enemyManager.delete_all_enemy -= KilledEnemy;
        attack.attacked_to_enemy -= DamagedThisEnemy;
        //敵がやられたときの演出などをここで入れる
        hp_ber_class.DeleteThisHpBer();
        Destroy(this.gameObject);
    }
    public void DamagedThisEnemy(AttackPackage attackPackage)
    {
        //この敵がダメージを受けたときの演出やHPの処理などをここに書く
        int damage = attackPackage.damage;
        switch(enemy_element)
        {
            case ElementType.Fire:
                if(attackPackage.element == ElementType.Water)
                {
                    float damage_f = damage * attackPackage.element_magnification;
                    damage = (int)damage_f;
                }
                else if(attackPackage.element == ElementType.Wind)
                {
                    float damage_f = damage / 2;
                    damage = (int)damage_f;
                }
                else{}
            break;
            case ElementType.Water:
            if(attackPackage.element == ElementType.Wind)
                {
                    float damage_f = damage * attackPackage.element_magnification;
                    damage = (int)damage_f;
                }
                else if(attackPackage.element == ElementType.Fire)
                {
                    float damage_f = damage / 2;
                    damage = (int)damage_f;
                }
                else{}
            break;
            case ElementType.Wind:
            if(attackPackage.element == ElementType.Fire)
                {
                    float damage_f = damage * attackPackage.element_magnification;
                    damage = (int)damage_f;
                }
                else if(attackPackage.element == ElementType.Water)
                {
                    float damage_f = damage / 2;
                    damage = (int)damage_f;
                }
                else{}
            break;
            case ElementType.Null:
            break;
            default:
            Debug.Log("この敵は未知の属性です");
            break;
        }
        enemy_current_hp -= damage;
        hp_ber_class.UpdateHPBer(enemy_current_hp, enemy_max_hp);
    }
    public void OnClicked()
    {
        enemyManager.EnemyOnClicked(enemy_number);
    }
}
