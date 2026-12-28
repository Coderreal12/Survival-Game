using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField] private DialogeScrips Debuger;
    private Queue<string> FullParagraph = new  Queue<string>();

    private void Start()
    {
        SetText(Debuger);
    }
    private void Update()
    {
    

        if (Keyboard.current.oKey.wasPressedThisFrame && FullParagraph.Count != 0)
        {
            Debug.Log(FullParagraph.Dequeue());
        }


    }
    public void SetText(DialogeScrips Sentence)
    {
        foreach(string x in Sentence.DialougeSentences)
        {
            FullParagraph.Enqueue(x);
        }
        
    }

}
