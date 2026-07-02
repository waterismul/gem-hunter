using UnityEngine;

public class PlayerRenderer : MonoBehaviour
{
    [SerializeField] private Transform playerModel;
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
}
