using UnityEngine;


[CreateAssetMenu(fileName = "WeaponScript", menuName = "Weapons_Details")]
public class WeaponScript : ScriptableObject
{
    [SerializeField] public string weaponType;
    [SerializeField] public float fireRate;
    [SerializeField] public float Damage;
    
    
}
 