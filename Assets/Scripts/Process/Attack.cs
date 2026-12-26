using System;
using System.Diagnostics;
using System.Dynamic;

[Serializable]public class Attack
{
    public event Action<AttackPackage> attacked_to_enemy;
    public event Action<AttackPackage> attacked_to_player;
    private Random random = new Random();
    public void AttackToEnemy
    (int module_attack, int enclosure_correction, int element_vote_correction,
    ElementType enclodure_element, ElementType attack_element,
    float critical_rate, float critical_magnification, float element_magnification, bool is_all_attack)
    {
        AttackPackage attackPackage = new AttackPackage();
        attackPackage.is_critical = false;
        int attack_power = (module_attack + enclosure_correction) * element_vote_correction;
        if(enclodure_element == attack_element)
        {
            attack_power = attack_power * 2;
        }
        float rnd = (float)random.NextDouble() * 100;
        if(rnd < critical_rate)
        {
            float attack_power_f = attack_power * critical_magnification;
            attack_power = (int)attack_power_f;
            attackPackage.is_critical = true;
        }
        attackPackage.damage = attack_power;
        attackPackage.element = attack_element;
        attackPackage.element_magnification = element_magnification;
        attackPackage.is_all_attack = is_all_attack;
        attacked_to_enemy?.Invoke(attackPackage);
    }

    public void AttackToPlayer(int enemy_attack, ElementType enemy_element,
    float critical_rate, float critical_magnification, float element_magnification)
    {
        AttackPackage attackPackage = new AttackPackage();
        int attack_power = enemy_attack;
        attackPackage.is_critical = false;
        float rnd = (float)random.NextDouble() * 100;
        if(rnd < critical_rate)
        {
            float attack_power_f = attack_power * critical_magnification;
            attack_power = (int)attack_power_f;
            attackPackage.is_critical = true;
        }
        attackPackage.damage = attack_power;
        attackPackage.element = enemy_element;
        attackPackage.element_magnification = element_magnification;
        attacked_to_player?.Invoke(attackPackage);
    }
}

[Serializable]public struct AttackPackage
{
    public int damage;
    public ElementType element;
    public float element_magnification;
    public bool is_critical;
    public bool is_all_attack;
}