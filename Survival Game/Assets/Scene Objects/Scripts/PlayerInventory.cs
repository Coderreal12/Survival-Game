
using Microsoft.Extensions.Logging.Abstractions;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerInventory : MonoBehaviour
{
    //Non- Serizable RaycastHits
    RaycastHit Hit;


    [Header("Raycast Variables")]
    [SerializeField] private float MaxRaycastDistance;
    [SerializeField] private Transform HoldingPoint;



    [Header("BackEnd")]
    [SerializeField] private InputActionReference Interact;
    [SerializeField] private InventoryManager playerInventory;
    private Dictionary<string, ItemInfo> PlayerItems = new();
    private Dictionary<string, int> NumberOfItems = new();
    private bool HoldingItem;

    private string TempString;
    private GameObject HoldingThisObject;

    //FOR FUTURE SELF: Dictionaries work by having the first value work as its index and the second being what data type it stores
    // For example in this script to acsess a value of the dictionary you use its string first and then it takes you to the Info it stores
    // Its an array but instead of saying (Imagine that it is an array of strings) Array[1] = "Helo" You would say Dictionary["Greeting"] = "Hello" ( If you say the dictionary like Dictionary<string, string>)
    // you CAN actually use a dictionary like an array too! If you set a dictionary like this: Dictionary<int, string> It works almost exactly like an array! likke dictionary[1] = string.!
    // So for my script I use a Dictionary with the index being a string (The ItemInfo.name !) and the value being a scriptable object. So when I go PlayerItems["Key"].name PlayerItems["Key"] returns the Item info and since.name is a apart of it then it will return the Name!
    



    void Update()
    {
        
        //Says what it does; If the Item is being looked att and the inventory is not full (Checks if the player count os not 9);
        if (ItemHasBeenLookedAtAndIsPickedUp() && PlayerInventoryIsNotFull())
        {
            StoreItem();
        }

        CheckIfItemShouldBeDropped();
        if(HoldingThisObject != null && playerInventory.CheckIfItemWasChanged(HoldingThisObject.GetComponent<HoldItemInfo>().ItemsInformation().ItemName))
        {
            Destroy(HoldingThisObject.gameObject);
            HoldingThisObject = null;
            HoldingItem = false;
        }
       

    }
    private void CheckIfItemShouldBeDropped()
    {//If the "Drop Item" Function is called (Explained in the other script) then remove the items from BOTH dictionaries
        if (playerInventory.CheckIfItemIsBeingHeldAndShouldBeDropped(ref TempString))
        {
            HoldingThisObject.GetComponent<Rigidbody>().isKinematic = false;
            HoldingThisObject = null;
            PlayerItems.Remove(TempString);
            NumberOfItems.Remove(TempString);
            //Debug.Log(TempString);
        } 
        //Else if the item is just being held Sets the stirng to the item being held.
        else if(playerInventory.CheckIfItemIsbeingHeld(ref TempString))
        {
            if(!HoldingItem)
            {
                if (HoldingThisObject != null)
                {
                    DestroyObject();
                }
                
                HoldingThisObject = null;
HoldingThisObject = Instantiate(PlayerItems[TempString].ItemItHolds);
            }

            
            
           
            
           
            //Then it will make the position = the grabpoint.
            HoldingThisObject.transform.position = HoldingPoint.transform.position;
            HoldingThisObject.GetComponent<Rigidbody>().isKinematic = true;
            
            HoldingItem = true;
        }
        //and Finaly if it is none of these then it will just be false.
        else
        {
            HoldingItem = false;
        }

    }
    private bool PlayerInventoryIsNotFull() => PlayerItems.Count <= 8;

   //1 Store
    private void StoreItem()
    {
        //Makes a temporary info that stores the Intems Scritpable object information. So tempinfo = Scriptable Object that holds all of the objects info.
        var tempItemInfo = Hit.collider.GetComponent<HoldItemInfo>().ItemsInformation();

        //If the object being picked up DOESNT already exsist in the players invetory:
        if (!PlayerItems.ContainsKey(tempItemInfo.ItemName))
        {
//Adds the ItemInfoAndTheItemType to the playeritems
        PlayerItems.Add(tempItemInfo.ItemName, tempItemInfo);
//Adds it to the number of items and sets the value to 1.
        NumberOfItems.Add(tempItemInfo.ItemName, 1);
//Sets the text of the item to the item name.
        playerInventory.AddItem(tempItemInfo.ItemName);
            Debug.Log("Item has been stored!");
        }
        //if it already has it in the inventory then get the index (The name) and then add 1 to the count.
        else 
        {
            
            NumberOfItems[tempItemInfo.name]++;
            
            
        }
    }

    private bool ItemHasBeenLookedAtAndIsPickedUp()
    {
        //Just the normal if the item is in the sight of the player and you have pressed the little grab button then return true blah blah blah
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


    public void DestroyObject()
    {
           if (HoldingItem) Destroy(HoldingThisObject.gameObject); 
    }
}
