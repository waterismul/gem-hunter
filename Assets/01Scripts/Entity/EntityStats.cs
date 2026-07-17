using UnityEngine;
using System.Linq;

[System.Serializable]
public struct EntityStats
{
    [Header("Level, Exp")] 
    public int level;//레벨
    public int exp;//경험치

    [Header("Current HP")] 
    [SerializeField] private Stat currentHP;

    [Header("Stats")] 
    [SerializeField] private Stat[] stats;
    

    // [Header("Attack")] stat 배열에 추가해서 사용
    // public float damage;//공격력
    // public float cooldownTime;//기본 공격 쿨타임
    // public float criticalChance;//크리티컬 확률
    // public float criticalMultiplier;//크리티컬 공격력

    [Header("Defencse")] 
    public readonly Stat CurrentHP=>currentHP; //현재 체력
    public readonly Stat GetStat(Stat stat) => stats.FirstOrDefault(s => s.StatType == stat.StatType);
    public readonly Stat GetStat(StatType statType)=>stats.FirstOrDefault(s=>s.StatType == statType);
    
    
    // public float maxHP;//최대 체력,,,,, stat 배열에 추가해서 사용
    // public float evasion; //회피율
}


