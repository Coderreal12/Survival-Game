using UnityEngine;

public class Object_Data : MonoBehaviour
{
    [SerializeField] private WeaponScript itemDetails;
    
    public WeaponScript Returns() => itemDetails;
    
}
