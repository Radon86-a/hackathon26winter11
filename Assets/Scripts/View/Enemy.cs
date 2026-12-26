using UnityEngine;
using UnityEngine.UI;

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
    public GameManager gameManager;
    public Attack attack;
    public GameObject hp_ber;
    public HPBer hp_ber_class;
    public DamageTextManager damageTextManager;
    public bool is_battling;
    private Image shadow_image;
    void Awake()
    {
        Transform childTransform = transform.Find("Shadow");
        if (childTransform != null)
        {
            shadow_image = childTransform.GetComponent<Image>();
        }
        shadow_image.fillAmount = 0f;
    }
    void Update()
    {
        if(is_battling)
        {
            timer -= Time.deltaTime;
            if (shadow_image != null)
            {
                shadow_image.fillAmount = timer/ enemy_attack_cooltime;
            }
        if(timer <= 0)
        {
            SEManager.Instance?.AttackFromEnemySE(enemy_id);
            attack.AttackToPlayer(enemy_attack, enemy_element,
            enemy_critical_rate, enemy_critical_magnification, enemy_element_magnification);
            timer = enemy_attack_cooltime;
        }
        if(enemy_current_hp <= 0)
        {
            KilledEnemy();
        }
        }
    }
    public void Initialize(EnemyManager Manager, GameManager Manager2, Attack get_attack,
    HPBerManager hPBerManager, DamageTextManager Manager3)
    {
        enemyManager = Manager;
        gameManager = Manager2;
        damageTextManager = Manager3;
        enemyManager.delete_all_enemy += KilledEnemy;
        gameManager.start_battle += StartBattle;
        gameManager.end_battle += EndBattle;
        attack = get_attack;
        attack.attacked_to_enemy += DamagedThisEnemy;
        Vector2 generate_position = new Vector2();
        RectTransform rectTransform = GetComponent<RectTransform>();
        generate_position.x = rectTransform.position.x;
        generate_position.y = rectTransform.position.y- 60f;
        hp_ber = hPBerManager.GenerateHPBer(generate_position);
        hp_ber_class = hp_ber.GetComponent<HPBer>();
        hp_ber_class.UpdateHPBer(enemy_current_hp, enemy_max_hp);
        is_battling = false;
    }
    public void StartBattle()
    {
        is_battling = true;
        timer = enemy_attack_cooltime;
    }
    public void EndBattle()
    {
        is_battling = false;
        shadow_image.fillAmount = 0f;
    }
    void KilledEnemy()
    {
        enemyManager.delete_all_enemy -= KilledEnemy;
        attack.attacked_to_enemy -= DamagedThisEnemy;
        gameManager.end_battle -= EndBattle;
        //敵がやられたときの演出などをここで入れる
        hp_ber_class.DeleteThisHpBer();
        enemyManager.enemies_number.Remove(enemy_number);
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
        if(enemyManager.hate_enemy == enemy_number || attackPackage.is_all_attack)
        {
            enemy_current_hp -= damage;
            hp_ber_class.UpdateHPBer(enemy_current_hp, enemy_max_hp);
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
    }
    public void OnClicked()
    {
        enemyManager.EnemyOnClicked(enemy_number);
    }
}
