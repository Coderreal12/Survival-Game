using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEditor.Searcher;




public class InventoryManager : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private TextMeshProUGUI[] InventoryTextSlots;
    [SerializeField] private Transform GrabPoint;
    [SerializeField] private Image[] Boxes;
    [SerializeField] private int AtBox;
    private string[] Slots = new string[8];
    
    [Header("Input")]
    [SerializeField] private InputActionReference[] Number;
    [SerializeField] private InputActionReference DropItem;
    [SerializeField] private InputActionReference Scroll;
    [SerializeField] private InputActionReference MoveRight;
    [SerializeField] private InputActionReference MoveLeft;
    int AmountOfBoxes;

    private struct BoxPackage
    {
       public Image Box;
       public TextMeshProUGUI TextField;
        public TextMeshProUGUI Amount;
    }


    private BoxPackage[] boxPackage = new BoxPackage[8];
    // Update is called once per frame


    void Start()
    {
        
        AmountOfBoxes = Boxes.Length - 1;
        



        for (int i = 0; i <= AmountOfBoxes; i++)
        {
            boxPackage[i].Box = Boxes[i];
            boxPackage[i].TextField = InventoryTextSlots[i];
        }


        SetEachInventorySlotToASpace();
        
    }

    

    void Update()
    {
        //playerInventory.DestroyObject(boxPackage[AtBox].TextField.text);

        GetTheSelectedBox();
        
    }
private void SetEachInventorySlotToASpace()
    {
        //First sets each Text to blank.
        foreach (var box in boxPackage)
        {
            box.TextField.SetText(" ");
        }
        

    }
    private void ClampBox()
    {
        //Function Just for Making sure the Box doesnt go over or under the limit.
        if (AtBox < 0) AtBox = Slots.Length - 1;
        else if (AtBox > Boxes.Length - 1) AtBox = 0;

    }
 private void RetrieveBoxInput()
    {
//Reads the value of the scroll Wheel
            //First method of input: Scroll Wheel.
            AtBox += ((int)Scroll.action.ReadValue<Vector2>().y);

            //Second Method of Input: Numbers

            //Sets X to 0 ;
            int x = 0;
        //Makes a loop foreach Action in the Number folder.
foreach (InputActionReference Action in Number)
 {
            //If the action was pressed then stop it 
                if (Action.action.WasPressedThisFrame())
                    {
            AtBox = x;
                break;
                }

            x++;
            }
            //Last Method Of Getting Input:  Left and Right Shoulders of controller.

            if (MoveRight.action.WasPressedThisFrame())
        {

            AtBox++;
        }

            else if (MoveLeft.action.WasPressedThisFrame())
        {
            AtBox--;
        }

    }
    private void GetTheSelectedBox()
    {

        RetrieveBoxInput();


            //Clamps the value of the scroll wheel
            ClampBox();

        //A for loop to set each box the black
        foreach(var box in boxPackage)
        {
             box.Box.color = new Color(0, 0, 0, .24f);
        }

        //Sets the Box at index of the Current Box it is on to white

        boxPackage[AtBox].Box.color = Color.white;
    }

   

    //This is the function that addes an item to the slot.
    public void AddItem(string Name)
    {
        //if the Box it wants to add the Item To an empty slot then Set the text and add it nomraly.
        if (boxPackage[AtBox].TextField.text == " ")
        {
            boxPackage[AtBox].TextField.SetText(Name);
        }
        // If the Box it was to add is currently Ocupied then add it to the right.
        else
        {
            AtBox++;
            ClampBox();
            AddItem(Name);
        }
        
    }


    public bool CheckIfItemIsBeingHeldAndShouldBeDropped(ref string Name)
    {
        //If the box it is in is NOT Occupied and you click Drop Then set the TextField to empty (" ") and return true.
        if (ThecurrentBoxIsOccupied() && DropItem.action.WasPressedThisFrame())
        {
            
            Name = boxPackage[AtBox].TextField.text;
            boxPackage[AtBox].TextField.SetText(" ");
            return true;
        }
        return false;
    }
       
    private  bool ThecurrentBoxIsOccupied()
    {
        return boxPackage[AtBox].TextField.text != " ";
    }
    

    // If the Item in the inventory that is currently being selected Not empty then return true with the name.
    public bool CheckIfItemIsbeingHeld(ref string Name)
    {
        if (ThecurrentBoxIsOccupied())
        {
            Name = boxPackage[AtBox].TextField.text;
            return true;
        }
        return false;
    }
    public bool CheckIfItemWasChanged(string OldBox)
    {
        return boxPackage[AtBox].TextField.text != OldBox;
    }


}
