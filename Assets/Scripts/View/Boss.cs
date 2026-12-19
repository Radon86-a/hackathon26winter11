using UnityEngine;

public class Boss : MonoBehaviour
{
    public int boss_id;
    public int boss_max_hp;
    public int boss_current_hp;
    public int boss_attack;
    public ElementType boss_element;
    public float boss_element_magnification;
    public float boss_attack_cooltime;
    public float timer;
    public float boss_critical_rate;
    public float boss_critical_magnification;
    public EnemyManager enemyManager;
    public GameManager gameManager;
    public Attack attack;
    public GameObject hp_ber;
    public HPBer hp_ber_class;
    public DamageTextManager damageTextManager;
    public bool is_battling;
    void Update()
    {
        if(is_battling)
        {
            timer -= Time.deltaTime;
        if(timer <= 0)
        {
            attack.AttackToPlayer(boss_attack, boss_element,
            boss_critical_rate, boss_critical_magnification, boss_element_magnification);
            timer = boss_attack_cooltime;
        }
        if(boss_current_hp <= 0)
        {
            KilledEnemy();
        }
        }
    }
    public void Initialize(EnemyManager Manager, GameManager Manager2,
    Attack get_attack, HPBerManager hPBerManager, DamageTextManager Manager3)
    {
        enemyManager = Manager;
        gameManager = Manager2;
        damageTextManager = Manager3;
        enemyManager.delete_all_enemy += KilledEnemy;
        gameManager.start_battle += StartBattle;
        attack = get_attack;
        attack.attacked_to_enemy += DamagedThisEnemy;
        Vector2 generate_position = new Vector2();
        RectTransform rectTransform = GetComponent<RectTransform>();
        generate_position.x = rectTransform.position.x;
        generate_position.y = rectTransform.position.y- 70f;
        hp_ber = hPBerManager.GenerateHPBer(generate_position);
        hp_ber_class = hp_ber.GetComponent<HPBer>();
        hp_ber_class.UpdateHPBer(boss_current_hp, boss_max_hp);
        is_battling = false;
    }
    public void StartBattle()
    {
        is_battling = true;
        timer = boss_attack_cooltime;
    }
    void KilledEnemy()
    {
        enemyManager.delete_all_enemy -= KilledEnemy;
        attack.attacked_to_enemy -= DamagedThisEnemy;
        //敵がやられたときの演出などをここで入れる
        hp_ber_class.DeleteThisHpBer();
        enemyManager.enemies_number.Remove(0);
        Destroy(this.gameObject);
    }
    public void DamagedThisEnemy(AttackPackage attackPackage)
    {
        //この敵がダメージを受けたときの演出やHPの処理などをここに書く
        int damage = attackPackage.damage;
        switch(boss_element)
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
        boss_current_hp -= damage;
        hp_ber_class.UpdateHPBer(boss_current_hp, boss_max_hp);
        Vector2 generate_position = new Vector2();
        RectTransform rectTransform = GetComponent<RectTransform>();
        generate_position.x = rectTransform.position.x;
        generate_position.y = rectTransform.position.y;
        if(attackPackage.is_critical)
        {
            damageTextManager.GenerateDamageText(generate_position, damage, Color.red);
        }else
        {
            damageTextManager.GenerateDamageText(generate_position, damage, Color.black);
        }
    }
    public void OnClicked()
    {
        enemyManager.EnemyOnClicked(0);
    }
}
