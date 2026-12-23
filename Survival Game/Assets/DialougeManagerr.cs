using UnityEngine;
using System.Collections;
using TMPro;
public class DialougeManagerr : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Text;

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Serialization", "UAC1009:Unsupported collection type for serialization", Justification = "<Pending>")]
    public Queue Sentences = new Queue();
    public DialogeScrips show;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartDialouge(DialogeScrips Dialouge)
    {
        show = Dialouge;
        
        //Clears the sentences
        Sentences.Clear();

        foreach(string sent in Dialouge.DialougeSentences)
        {
            Sentences.Enqueue(sent);
        }

        
        DisplaySentences();

    }

    public void DisplaySentences()
    {
        if (Sentences.Count == 0)
        {
            Text.SetText(" ");
            return;
        }

        var sent = Sentences.Dequeue();
        Text.SetText(sent.ToString());

    }
}
