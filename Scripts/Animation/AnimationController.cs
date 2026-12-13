using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] ReloadManager reloadManager;
    [SerializeField] AnimationClip animationClip;
    [SerializeField] IKController ikController;
    [SerializeField] KnifeExecute knifeExecute;
    float reloadLayerGoal;
    float reloadLayerWeight;
    Vector2 MoveInput;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        SetMainAnimations();
        SetSubAnimations();
        SetAimLayerAnimations();
        reloadLayerWeight = Mathf.MoveTowards(reloadLayerWeight, reloadLayerGoal, Time.deltaTime / ikController.BlendDuration);
        animator.SetLayerWeight(2, reloadLayerWeight);
    }

    void OnEnable()
    {
        InputManager.OnMove += MoveInputs;
        reloadManager.OnReloadingState += SetReloadingLayers;
        knifeExecute.OnPlayerExecutingEnemy += SetExecuteAnimation;
    }
    void OnDisable()
    {
        InputManager.OnMove -= MoveInputs;
        reloadManager.OnReloadingState -= SetReloadingLayers;
        knifeExecute.OnPlayerExecutingEnemy -= SetExecuteAnimation;
    }

    void MoveInputs(Vector2 value)
    {
        MoveInput = value;
    }

    void SetMainAnimations()
    {
        animator.SetInteger("MainState", (int)PlayerStateManager.Instance.CurrentMainState);
    }
    void SetSubAnimations()
    {
        bool isCrouching = PlayerStateManager.Instance.IsMouseCrouching || PlayerStateManager.Instance.CrouchLocked;
        animator.SetFloat("IsCrouching",isCrouching ? 0f : 1f
        ,0.15f,Time.deltaTime);
        animator.SetFloat("MoveX", MoveInput.x, 0.6f, Time.deltaTime);
        animator.SetFloat("MoveY", MoveInput.y, 0.6f, Time.deltaTime);
    }

    void SetAimLayerAnimations()
    {
        animator.SetBool("IsAiming",PlayerStateManager.Instance.IsAiming);
        animator.SetLayerWeight(1,PlayerStateManager.Instance.IsAiming? 1f : 0f);
    }

    void SetReloadingLayers(bool value)
    {
        animator.SetBool("IsReloading", value);
        animator.SetFloat("ReloadSpeed", animationClip.length / WeaponDirector.Instance.CurrentWeapon.ReloadTime);
        reloadLayerGoal = value ? 1f : 0f;
    }

    void SetExecuteAnimation(bool value)
    {
        animator.SetBool("Execute", value);
    }

}
