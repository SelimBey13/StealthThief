using System.Collections;
using UnityEngine;

public class SlideRecoil : MonoBehaviour
{
    [SerializeField] Transform slideNormalTransform;
    [SerializeField] Transform slidedTransform;
    [SerializeField] Transform slideObjectTransform;
    Vector3 originalTransform;
    Vector3 originalSlidedTransform;
    Coroutine slideCoroutine;
    float weaponResetTime;

    private void Start()
    {
        weaponResetTime = WeaponDirector.Instance.GamePistolData.WeaponResetTime;
    }

    public void RecoilSlide()
    {
        if (slideCoroutine != null) { return; }

        slideCoroutine = StartCoroutine(SlideWeaponRecoil(weaponResetTime));
    }
    IEnumerator SlideWeaponRecoil(float resetTime)
    {
        float time = 0f;
        originalTransform = slideNormalTransform.localPosition;
        originalSlidedTransform = slidedTransform.localPosition;

        while (time < resetTime/2)
        {
            time += Time.deltaTime;
            slideObjectTransform.localPosition = Vector3.Lerp(originalTransform, originalSlidedTransform, 2 * time / resetTime);
            yield return null;
        }
        time = 0f;
        while (time < resetTime/2)
        {
            time += Time.deltaTime;
            slideObjectTransform.localPosition = Vector3.Lerp(originalSlidedTransform, originalTransform, 2 * time/ resetTime);
            yield return null;
        }

        slideObjectTransform.localPosition = slideNormalTransform.localPosition;
        slideCoroutine = null;
    }
}
