using System;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    Vector3 fireDirection;
    Rigidbody firedRigidbody;
    bool canShoot = true;
    [SerializeField] RectTransform crosshairRectTransform;
    Vector3 crosshairScreenPosition;
    Vector3 viewportPoint;
    Ray ray;
    [SerializeField] Camera mainCamera;
    [SerializeField] private float bulletRange;
    public event Action<Enemy> OnPlayerShootEnemy;
    public event Action<RaycastHit,Vector3> OnHitInfos;
    public event Action OnBulletFired;
    [SerializeField] ReloadManager reloadManager;
    WeaponData gamePistol;
    bool isAmmoDone;
    bool isReloading;

    void Start()
    {
        crosshairScreenPosition = crosshairRectTransform.position;
        gamePistol = WeaponDirector.Instance.GamePistolData;
    }
    void OnEnable()
    {
        PlayerStateManager.OnFire += PlayerShoot;
        reloadManager.OnAmmoDone += AmmoDone;
        reloadManager.OnReloadingState += ReloadingState;

    }
    void OnDisable()
    {
        PlayerStateManager.OnFire -= PlayerShoot;
        reloadManager.OnAmmoDone -= AmmoDone;
        reloadManager.OnReloadingState -= ReloadingState;
    }

    void PlayerShoot(bool value)
    {
        if (!canShoot || isAmmoDone || isReloading) { return; }
        if(value && PlayerStateManager.Instance.IsAiming)
        {
            canShoot = false;
            Invoke(nameof(ShootPermision), gamePistol.WeaponResetTime);
            OnBulletFired?.Invoke();
            viewportPoint = mainCamera.ScreenToViewportPoint(crosshairScreenPosition);
            ray = mainCamera.ViewportPointToRay(viewportPoint);

            if(Physics.Raycast(ray, out RaycastHit hit,bulletRange))
            {
                Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
                fireDirection = (hit.transform.position - transform.position).normalized;
                OnHitInfos?.Invoke(hit,fireDirection);
                firedRigidbody = hit.rigidbody;
                if(enemy != null)
                {
                    enemy.EnemyShot(fireDirection,firedRigidbody);
                    OnPlayerShootEnemy?.Invoke(enemy);
                }
            }
        }
    }

    void ShootPermision()
    {
        canShoot = true;
    }
    void AmmoDone(bool value)
    {
        isAmmoDone = value;
    }
    void ReloadingState(bool value)
    {
        isReloading = value;
    }

}
