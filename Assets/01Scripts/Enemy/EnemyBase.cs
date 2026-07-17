using UnityEngine;

public class EnemyBase : EntityBase
{
    [SerializeField] private Transform hudPoint;
    [SerializeField] private GameObject uiPrefab;
    private void Awake()
    {
        Setup();
    }

    protected override void Setup()
    {
        //기본체력은 DefaultValue에 할당하므로 추가체력(BonusValue)만설정
        Stats.GetStat(StatType.HP).BonusValue = 50 * (Stats.level - 1);
        base.Setup();
    }

    public void Initialize(Transform parent)
    {
        GameObject clone = Instantiate(uiPrefab, parent);
        clone.transform.localScale = Vector3.one;
        clone.GetComponent<FollowTargetUI>().Setup(hudPoint);
        clone.GetComponentInChildren<UIHP>().Setup(this);
    }
}
