using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemy_id;
    public int enemy_number;
    public int enemy_hp;
    public int enemy_attack;
    public ElementType enemy_element;
    public float enemy_element_magnification;
    public float enemy_attack_cooltime;
    public float timer;
    public float enemy_critical_rate;
    public float enemy_critical_magnification;
    void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            //攻撃のコードをここに書く
            timer = enemy_attack_cooltime;
        }
        if(enemy_hp <= 0)
        {
            KilledEnemy();
        }
    }
    void KilledEnemy()
    {
        //敵がやられたときの演出などをここで入れる
        Destroy(this.gameObject);
    }
    public void DamagedThisEnemy(int damage)
    {
        //この敵がダメージを受けたときの演出やHPの処理などをここに書く
        enemy_hp -= damage;
    }
}
