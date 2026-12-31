using UnityEngine;

public class HoldItemInfo : MonoBehaviour
{
    [SerializeField] private ItemInfo itemInfo;

    public ItemInfo ItemsInformation() => itemInfo;
    
}
