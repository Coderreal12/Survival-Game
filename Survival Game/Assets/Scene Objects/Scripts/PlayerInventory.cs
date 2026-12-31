using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    //Non- Serizable RaycastHits
    RaycastHit Hit;


    [Header("Raycast Variables")]
    [SerializeField] private float MaxRaycastDistance;
    [SerializeField] private InputActionReference Interact;
    [SerializeField] private InventoryManager playerInventory;
    private Dictionary<string, ItemInfo> PlayerItems = new();
    private Dictionary<string, int> NumberOfItems = new();
    private string TempString;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        

        if (ItemHasBeenLookedAtAndIsPickedUp() && PlayerInventoryIsNotFull())
        {
            StoreItem();
            AddItemToInventory();
        }
        
        //Working on: Getting the object and dropping it.
        //First: I need to check if it is holding an item acsess it in my dictionary and then if T is pressed It will drop.

        if (playerInventory.CheckIfItemIsBeingHeld(ref TempString))
        {
            GameObject Tempgame = Instantiate(PlayerItems[TempString].ItemItHolds);
            Tempgame.transform.position = transform.position + transform.forward * 3 ;
            PlayerItems.Remove(TempString);
            NumberOfItems.Remove(TempString);
            //Debug.Log(TempString);
        }

    }

    private bool PlayerInventoryIsNotFull() => PlayerItems.Count <= 9;

    //A dictionary works by having the index of the number NOT a number but any value you want, and it can hold ANY data type in the right side. 
    private void StoreItem()
    {
        //Makes a temporary info that stores the Intems Scritpable object information.
        var tempItemInfo = Hit.collider.GetComponent<HoldItemInfo>().ItemsInformation();

        if (!PlayerItems.ContainsKey(tempItemInfo.ItemName))
        {
//Adds the ItemInfoAndTheItemType
        PlayerItems.Add(tempItemInfo.ItemName, tempItemInfo);
        NumberOfItems.Add(tempItemInfo.ItemName, 1);
        playerInventory.AddItem(tempItemInfo.ItemName);
            Debug.Log("Item has been stored!");
        }
        else 
        {

            NumberOfItems[tempItemInfo.name]++;
            
            
        }


        
        
        
    }

    private bool ItemHasBeenLookedAtAndIsPickedUp()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        Physics.Raycast(ray,out Hit, MaxRaycastDistance);
        

        if (Hit.collider != null && Hit.collider.CompareTag("Item") && Interact.action.WasPressedThisFrame())
        {
            Destroy(Hit.collider.gameObject);
            return true;
        }
        else
            return false;
       
    }


    private void AddItemToInventory()
    {

    }
}
