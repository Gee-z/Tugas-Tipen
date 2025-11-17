using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "StatSO", menuName = "ScriptableObject/StatSO")]
public class StatSO : ScriptableObject
{
    public string entityName;
    public int hp;
    public int dmg;
    public RuntimeAnimatorController controller;
}
