using System;

public class Attack
{
    private Random random = new Random();
    public void AttackToEnemy
    (int module_attack, int enclosure_correction, int element_vote_correction,
    ElementType enclodure_element, ElementType attack_element,
    float critical_rate, float critical_magnification)
    {
        int attack_power = (module_attack + enclosure_correction) * element_vote_correction;
        if(enclodure_element == attack_element)
        {
            attack_power = attack_power * 2;
        }
        float rnd = (float)random.NextDouble() * 10;
        if(rnd < critical_rate)
        {
            float attack_power_f = attack_power * critical_magnification;
            attack_power = (int)attack_power_f;
        }

    }

    public void AttackToPlayer(int enemy_attack)
    {
        int attack_power = enemy_attack;
    }
}
