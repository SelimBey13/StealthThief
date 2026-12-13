using System.Collections;
using UnityEngine;

public class IKController : MonoBehaviour
{
    Animator anim;
    [SerializeField] RectTransform crosshairRectTransform;
    [SerializeField] private float armLength;
    [SerializeField] private Vector3 rightHandRotationOffset;
    [SerializeField] private Vector3 rightHandRotationUp;
    [SerializeField] private Vector3 leftHandRotationOffset;
    [SerializeField] private Vector3 leftHandRotationUp;
    [SerializeField] private Vector3 leftHandOffset;
    [SerializeField] private Camera mainCamera;
    [SerializeField] Transform shoulder;
    [SerializeField] PlayerShooting playerShooting;
    [SerializeField] ReloadManager reloadManager;
    [Header("IKDirections")]
    [SerializeField] float rightWeight;
    [SerializeField] float downWeight;
    [SerializeField] float frontWeight;
    float aimWeight;
    float bodyWeight;
    Vector3 smoothedTarget;
    [SerializeField] private float blendDuration;
    public float BlendDuration => blendDuration;
    Coroutine recoilCoroutine;
    Vector3 originalROffSet;
    Vector3 originalLOffSet;
    bool isReloading;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }
    private void Start()
    {
        originalROffSet = rightHandRotationOffset;
        originalLOffSet = leftHandRotationOffset;
    }

    private void OnEnable()
    {
        playerShooting.OnBulletFired += FireRecoilSystem;
        reloadManager.OnReloadingVisual += ReloadingWeightChanger;
    }

    private void OnDisable()
    {
        playerShooting.OnBulletFired -= FireRecoilSystem;
        reloadManager.OnReloadingVisual -= ReloadingWeightChanger;
    }

    void FireRecoilSystem()
    {
        if(recoilCoroutine != null)
        {
           StopCoroutine(recoilCoroutine);
        }

        recoilCoroutine = StartCoroutine(RecoilCoroutine(WeaponDirector.Instance.CurrentWeapon.WeaponResetTime));
    }

void OnAnimatorIK(int layerIndex)
    {
        if(layerIndex != 1) return;

            Vector3 crosshairScreenPos = crosshairRectTransform.position;
            Vector3 viewportPoint = mainCamera.ScreenToViewportPoint(crosshairScreenPos);
            Ray ray = mainCamera.ViewportPointToRay(viewportPoint);

            Vector3 targetPosition;
            float goal;
            float bodyGoal = PlayerStateManager.Instance.IsAiming ? 1f : 0f;   

            if(isReloading)
            {
                goal = 0f;
            }
            else
            {
                goal = PlayerStateManager.Instance.IsAiming ? 1f : 0f;
            }
            aimWeight = Mathf.MoveTowards(aimWeight, goal, Time.deltaTime / blendDuration);
            bodyWeight = Mathf.MoveTowards(bodyWeight, bodyGoal, Time.deltaTime / blendDuration);
            

            if(Physics.Raycast(ray,out RaycastHit hit, 50f))
            {
                if(hit.distance <=2f)
                {
                    targetPosition = ray.GetPoint(2f); // duvarın yakınında sorun cıkmasın
                    
                }
/*
                else if(hit.distance <1f)
                {
                    //Aim durumunu iptal et. Silahı yukarıya doğrult.
                }
*/
                else
                {
                    targetPosition = hit.point;

                }
            }
            else
            {
                targetPosition = ray.GetPoint(25f);
            }

            smoothedTarget = Vector3.Lerp(smoothedTarget, targetPosition, 15f * Time.deltaTime);

            Vector3 aimDirection = (smoothedTarget - shoulder.position).normalized;
            Vector3 handTarget = shoulder.position + aimDirection * armLength;

        Vector3 flatDirection = Vector3.ProjectOnPlane(aimDirection,Vector3.up).normalized;
        Vector3 aimRight = Vector3.Cross(Vector3.up,flatDirection);
        Vector3 rightEl = shoulder.transform.position + (aimRight * rightWeight) + (Vector3.down * downWeight) + (flatDirection * frontWeight);
        Vector3 leftEl = shoulder.transform.position + (aimRight * -rightWeight) + (Vector3.down * downWeight) + (flatDirection * frontWeight);



        Quaternion rightHandRotation = Quaternion.LookRotation(aimDirection) * Quaternion.Euler(rightHandRotationOffset);
            Quaternion leftHandRotation = Quaternion.LookRotation(aimDirection) * Quaternion.Euler(leftHandRotationOffset);

            Vector3 leftHandTarget = handTarget + rightHandRotation * leftHandOffset;

            anim.SetIKPositionWeight(AvatarIKGoal.RightHand, aimWeight);
            anim.SetIKPosition(AvatarIKGoal.RightHand, handTarget);

            anim.SetIKPositionWeight(AvatarIKGoal.LeftHand, aimWeight);
            anim.SetIKPosition(AvatarIKGoal.LeftHand, leftHandTarget);

            


            anim.SetIKRotationWeight(AvatarIKGoal.RightHand, aimWeight);
            anim.SetIKRotation(AvatarIKGoal.RightHand, rightHandRotation);

            anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, aimWeight);
            anim.SetIKRotation(AvatarIKGoal.LeftHand, leftHandRotation);

            anim.SetIKHintPositionWeight(AvatarIKHint.RightElbow, aimWeight);
            anim.SetIKHintPosition(AvatarIKHint.RightElbow, rightEl);

            anim.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, aimWeight);
            anim.SetIKHintPosition(AvatarIKHint.LeftElbow, leftEl);

            anim.SetLookAtWeight(
                weight: bodyWeight,      // genel etki
                bodyWeight: 0.5f, // GÖVDENİN ne kadar döneceği
                headWeight: 0.1f, // KAFANIN ne kadar döneceği
                eyesWeight: 0.5f,  // gözlerin ne kadar döneceği
                clampWeight: 0.3f  // aşırı bükülmeyi sınırlama
                );
            anim.SetLookAtPosition(smoothedTarget);
    }

    IEnumerator RecoilCoroutine(float gunRecoilTime)
    {
        float time = 0f;

        Vector3 targetRRotation = originalROffSet;
        Vector3 targetLRotation = originalLOffSet;


        targetRRotation.x += rightHandRotationUp.x;
        targetLRotation.x += leftHandRotationUp.x;

        while(time < gunRecoilTime/2)
        {
            rightHandRotationOffset = Vector3.Lerp(originalROffSet, targetRRotation, 2*time/gunRecoilTime);
            leftHandRotationOffset = Vector3.Lerp(originalLOffSet, targetLRotation, 2*time / gunRecoilTime);
            time += Time.deltaTime;
            yield return null;
        }

        targetRRotation = rightHandRotationOffset;
        targetLRotation = leftHandRotationOffset;

        while(time < gunRecoilTime)
        {
            rightHandRotationOffset = Vector3.Lerp(targetRRotation, originalROffSet, 2 * (time - (gunRecoilTime / 2)) / gunRecoilTime);
            leftHandRotationOffset = Vector3.Lerp(targetLRotation, originalLOffSet, 2* (time - (gunRecoilTime / 2) )/ gunRecoilTime);
            time += Time.deltaTime;
            yield return null;
        }

        rightHandRotationOffset = originalROffSet;
        leftHandRotationOffset = originalLOffSet;

        recoilCoroutine = null;
    }

    void ReloadingWeightChanger(bool value)
    {
        isReloading = value;
    }
}
