using UnityEngine;

[CreateAssetMenu]
public class WeaponData : ScriptableObject
{
    [SerializeField] private WeaponType weaponType;
    [SerializeField] private string weaponName;
    [SerializeField] private int weaponDamage;

    [SerializeField] private float weaponResetTime;
    public float WeaponResetTime => weaponResetTime;

    [SerializeField] private float reloadTime;
    public float ReloadTime => reloadTime;

    [SerializeField] private int ammoCount;
    public int AmmoCount => ammoCount;

    [SerializeField] private int magazineCount;
    public int MagazineCount => magazineCount;

    [SerializeField] private GameObject weaponPrefab;

    public WeaponType WeaponType => weaponType;
    public string WeaponName => weaponName;
    public int WeaponDamage => weaponDamage;
    public GameObject WeaponPrefab => weaponPrefab;

}
