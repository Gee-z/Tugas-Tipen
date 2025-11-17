using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStat : BaseEntityStat
{
    public StatSO playerStatSO;
    private void Start()
    {
        SetStat(playerStatSO);
    }
    override public void TakeDamage(int _dmg)
    {
        base.TakeDamage(_dmg);
        if (hp <= 0)
        {
            anim.SetTrigger("Death");
            GameManager.instance.LockAttack();
            GameManager.instance.PlayerDeath();
        }
    }
    
}
