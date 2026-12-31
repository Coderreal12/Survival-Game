
using UnityEngine;

[CreateAssetMenu(fileName = "ItemInfo", menuName = "Scriptable Objects/ItemInfo")]
public class ItemInfo : ScriptableObject
{
    public GameObject ItemItHolds;
    public string ItemType;
    public string ItemName;
    public float KeyPassword;
    public float HealAmount;
    public float StaminaAmount;
    
}
