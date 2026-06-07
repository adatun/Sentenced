using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Sentenced/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;     
    public float damage;         
    public float range;          
    public float fireRate;     
} 