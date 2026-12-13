using UnityEngine;

public class WeaponAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] PlayerShooting playerShooting;
    [SerializeField] ReloadManager reloadManager;
    [SerializeField] AudioClip fireClip;
    [SerializeField] AudioClip reloadClip;
    [SerializeField] AudioClip stabFirstClip;
    [SerializeField] AudioClip stabSecondClip;
    [SerializeField] float stabVolume;
    [SerializeField] WeaponDirector weaponDirector;
    [SerializeField] AudioClip pistolEquipClip;
    [SerializeField] AudioClip knifeEquipClip;
    [SerializeField] AudioClip holsterClip;

    void OnEnable()
    {
        playerShooting.OnBulletFired += PlayFire;
        reloadManager.OnReloadingState += PlayReload;
        EnemyInteractable.OnPlayerExecuteEnemy += PlayStab;
        weaponDirector.OnWeaponChanged += PlayEquip;
    }

    void OnDisable()
    {
        playerShooting.OnBulletFired -= PlayFire;
        reloadManager.OnReloadingState -= PlayReload;
        EnemyInteractable.OnPlayerExecuteEnemy -= PlayStab;
        weaponDirector.OnWeaponChanged -= PlayEquip;
    }

    void PlayEquip(WeaponData weapon)
    {
        if (weapon == null)
        {
            audioSource.PlayOneShot(holsterClip);
        }
        else if (weapon == weaponDirector.GamePistolData)
        {
            audioSource.PlayOneShot(pistolEquipClip);
        }
        else
        {
            audioSource.PlayOneShot(knifeEquipClip);
        }
    }

    void PlayFire()
    {
        audioSource.PlayOneShot(fireClip);
    }

    void PlayReload(bool isReloading)
    {
        if (isReloading)
        {
            audioSource.PlayOneShot(reloadClip);
        }
    }

    void PlayStab(Enemy enemy)
    {
        Invoke(nameof(PlayStabFirstAudio), 0.2f);
    }

    void PlayStabFirstAudio()
    {
        audioSource.PlayOneShot(stabFirstClip, stabVolume);
        Invoke(nameof(PlayStabSecondAudio), stabFirstClip.length);
    }
    void PlayStabSecondAudio()
    {
        audioSource.PlayOneShot(stabSecondClip, stabVolume);
    }
}
