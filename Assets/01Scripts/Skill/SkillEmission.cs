using UnityEngine;

public class SkillEmission : SkillBase
{
   

   public override void OnLevelUp()
   {
      //레벨이 0에서 1로 늘때는 스탯이 증가하지 않도록 설정
      if (currentLevel <= 1) return;
      
      //공격 스킬 레벨업 시 공격력 등 스탯 갱신
      skillTemplate.attackBuffStats.ForEach(stat =>
      {
         GetStat(stat).BonusValue += stat.DefaultValue;
      });
   }

   public override void OnSkill()
   {
      //스킬이 사용할 수 있는 상태인지 검사(쿨타임)
      if (isSkillAvaliable == true)
      {
         GameObject projectile = GameObject.Instantiate(skillTemplate.projectile,spawnPoint.position, Quaternion.identity);
         projectile.GetComponent<ProjectileBase>().Setup(owner.Target, GetStat(StatType.Damage).Value);
         
         Debug.Log($"플레이어 : {owner.transform.position}");
         Debug.Log($"SpawnPoint : {spawnPoint.position}");
         Debug.Log($"발사체 생성 : {projectile.transform.position}");
         Debug.Log($"타겟 : {owner.Target.transform.position}");

         isSkillAvaliable = false;
         currentCooldownTime = Time.time;
      }
   }
}
