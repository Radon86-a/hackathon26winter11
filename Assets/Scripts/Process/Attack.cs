using System;

public class Attack
{
    public event EventHandler attack_to_enemy;
    public void AttackToEnemy(int module_attack, int enclosure_correction,int element_vote_correction, string enclodure_element, string attack_element)
    {
        int attack_power = (module_attack + enclosure_correction) * element_vote_correction;
        if(enclodure_element == attack_element)
        {
            attack_power = attack_power * 2;
        }
    }

    public void AttackToPlayer(int enemy_attack)
    {
        int attack_power = enemy_attack;
    }
}
