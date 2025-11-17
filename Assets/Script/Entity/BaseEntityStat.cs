using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEntityStat : MonoBehaviour
{
    protected StatSO stat;
    protected string entityName;
    protected int hp;
    protected int dmg;
    protected Animator anim;
    public virtual void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public virtual void SetStat(StatSO _stat)
    {
        stat = _stat;
        hp = stat.hp;
        dmg = stat.dmg; 
        entityName = stat.entityName;
        anim.runtimeAnimatorController  = stat.controller;
    }
    public virtual void TakeDamage(int _dmg)
    {
        hp -= _dmg;
    }
    public virtual string GetEntityName()
    {
        return entityName;
    }
    public virtual int GetMaxHP()
    {
        return stat.hp;
    }
    public virtual int GetHP()
    {
        return hp;
    }
    public virtual int DealDamage()
    {
        anim.SetTrigger("Attack");
        return dmg;
    }
}
