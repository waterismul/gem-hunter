using UnityEngine;
using UnityEngine.Diagnostics;

public class PlayerRenderer : MonoBehaviour
{
    [SerializeField] private Transform playerModel;
    [SerializeField] private Transform playerArmsModel;
    [SerializeField] private ParticleSystem footStepEffect;
    private ParticleSystem.EmissionModule footEmission;
    private Animator animator;

    private void Awake()
    {
        footEmission = footStepEffect.emission;
        animator = GetComponent<Animator>();
    }

    public void OnMovement(float speed)
    {
        animator.SetFloat("moveSpeed", speed);
    }

    public void OnFootStepEffect(bool isMoved) //이동 중이여야 먼지 effect날리게
    {
        footEmission.rateOverTime = isMoved == true ? 20 : 0;
    }
    
    public void SpriteFlipx(float x)
    {
        Vector3 currentScale = playerModel.localScale;
        currentScale.x = x < 0 ? -1.5f : 1.5f; //부모가 1 이고, 자식은 1.5씩임 Scale이. 음수값만 적용하고 나머지는 똑같이 하려고 local
        playerModel.localScale = currentScale;
    }

    public void LookRotation(PlayerBase playerBase)
    {
        if (playerBase.IsMoved == true)
        {
            playerArmsModel.rotation = Quaternion.identity;
        }
        else
        {
            if (playerBase.Target == null) return;

            Vector3 target = playerBase.Target.MiddlePoint;
            //목표물이 플레이어 왼쪽이라면 -1, 오른쪽이라면1
            float flip = target.x - transform.position.x < 0 ? -1 : 1;
            //플레이어 좌우 반전
            SpriteFlipx(flip);
            //플레이어 무기 회전
            //왼쪽을 볼때는 부모 오브젝트에 의해 회전이 적용되어
            //무기 방향이 틀어지므로 180만큼 가중치를 줌
            playerArmsModel.rotation = Utils.RotateToTarget(playerArmsModel.position, target, (1 - flip) * 90);
        }
    }
}
