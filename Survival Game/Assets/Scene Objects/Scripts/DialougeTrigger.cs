using UnityEngine;
using UnityEngine.InputSystem;


public class DialougeTrigger : MonoBehaviour
{

    [SerializeField] DialogeScrips DialogeInfo;
    [SerializeField] DialougeManagerr Manager;



    private void Start()
    {
        Manager.StartDialouge(DialogeInfo);
    }

    private void Update()
    {
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            Manager.DisplaySentences();
        }
        if (Manager.Sentences.Count == 0 || Manager.show != DialogeInfo) Destroy(this);
    }

   
    
}