using System;
using System.Collections;
using UnityEngine;

public class ReloadManager : MonoBehaviour
{
    private int WeaponAmmoCount;
    private int WeaponMagazineCount;
    private int currentAmmoCount;
    private int currentMagazineCount;
    private bool canReload;
    [SerializeField] PlayerShooting playerShooting;
    [SerializeField] IKController ikController;
    public event Action<bool> OnAmmoDone;
    public event Action<bool> OnReloadingState;
    public event Action<bool> OnReloadingVisual;
    public event Action<int> OnAmmoCountChanged;
    public event Action<int> OnMagazineCountChanged;
    WeaponData pistolData;
    Coroutine reloadCoroutine;

    private void Start()
    {
        canReload = false;
        pistolData = WeaponDirector.Instance.GamePistolData;
        WeaponAmmoCount = pistolData.AmmoCount;
        WeaponMagazineCount = pistolData.MagazineCount;
        currentAmmoCount = WeaponAmmoCount;
        currentMagazineCount= WeaponMagazineCount;

        OnAmmoCountChanged?.Invoke(currentAmmoCount);
        OnMagazineCountChanged?.Invoke(currentMagazineCount);
    }

    private void OnEnable()
    {
        playerShooting.OnBulletFired += SetCurrentAmmo;
        InputManager.OnReload += IsReloading;
    }
    private void OnDisable()
    {
        playerShooting.OnBulletFired -= SetCurrentAmmo;
        InputManager.OnReload -= IsReloading;
    }

    void SetCurrentAmmo()
    {
        if (currentAmmoCount > 0)
        {
            currentAmmoCount--;
            OnAmmoCountChanged?.Invoke(currentAmmoCount);
            canReload = true;
            
            if (currentAmmoCount == 0)
            {
                OnAmmoDone?.Invoke(true);
            }
        }

        if (currentAmmoCount != WeaponAmmoCount) { canReload = true; }
    }

    void Reload()
    {
        if(currentMagazineCount != 0)
        {
            if(reloadCoroutine != null)
            {
                StopCoroutine(reloadCoroutine);
            }
            reloadCoroutine = StartCoroutine(ReloadTimer(pistolData.ReloadTime));
        }
    }

    void IsReloading(bool value)
    {
        if(WeaponDirector.Instance.CurrentWeapon == null) { return; }
        if(WeaponDirector.Instance.CurrentWeapon.WeaponType != WeaponType.Pistol) { return; }

        if(value && canReload)
        {
            Reload();
        }
    }
    IEnumerator ReloadTimer(float time)
    {
        OnReloadingState?.Invoke(true);
        OnReloadingVisual?.Invoke(true);
        canReload = false;

        yield return new WaitForSeconds(time - ikController.BlendDuration);
        OnReloadingVisual?.Invoke(false);

        yield return new WaitForSeconds(ikController.BlendDuration);

        currentMagazineCount--;
        OnMagazineCountChanged?.Invoke(currentMagazineCount);
        currentAmmoCount = WeaponAmmoCount;
        OnAmmoCountChanged?.Invoke(currentAmmoCount);
        canReload = false;
        OnAmmoDone?.Invoke(false);
        OnReloadingState?.Invoke(false);
    }
}
