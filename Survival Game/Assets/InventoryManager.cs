using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using NUnit.Framework;
using JetBrains.Annotations;
using Newtonsoft.Json.Bson;
using Unity.Collections.LowLevel.Unsafe;


public class InventoryManager : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private TextMeshProUGUI[] InventoryTextSlots;
    [SerializeField] private InputActionReference Scroll;
    [SerializeField] private Image[] Boxes;
    [SerializeField] private int AtBox;
    private string[] Slots = new string[8];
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
        GetTheSelectedBox();
        
    }
private void SetEachInventorySlotToASpace()
    {

        for (int i = 0; i <= AmountOfBoxes; i++)
        {
            boxPackage[i].TextField.SetText(" ");
        }

    }
    private void ClampBox()
    {
        if (AtBox < 0) AtBox = Slots.Length - 1;
        else if (AtBox > Boxes.Length - 1) AtBox = 0;

    }

    private void GetTheSelectedBox()
    {
        //Reads the value of the scroll Wheel
        AtBox += ((int)Scroll.action.ReadValue<Vector2>().y);
        //Clamps the value of the scroll wheel
        ClampBox();

        //A for loop to set each box the black
        for (int i = 0; i <= AmountOfBoxes; i++)
        {
            boxPackage[i].Box.color = new Color(0, 0, 0, .24f);
        }
        
        //Sets the Box at index of the Scroll Wheel value to white
        boxPackage[AtBox].Box.color = Color.white;
    }

    public void AddItem(string Name)
    {
        if (boxPackage[AtBox].TextField.text == " ")
        {
            boxPackage[AtBox].TextField.SetText(Name);
        }
        else
        {
            AtBox++;
            ClampBox();
            AddItem(Name);
        }
        
    }

}
