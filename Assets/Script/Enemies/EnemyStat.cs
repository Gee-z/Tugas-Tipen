using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStat : BaseEntityStat
{

    public override void TakeDamage(int _dmg)
    {
        base.TakeDamage(_dmg);
        if (hp <= 0)
        {
            anim.SetTrigger("Death");
            GameManager.instance.LockAttack();
            Invoke("OnDeath", 2f);
        }
    }
    public void OnDeath()
    {
        Destroy(gameObject);
        GameManager.instance.NextRound();
    }
}
