using UnityEngine;
using UnityEngine.InputSystem;

public class TriggerDialougeAtHItbox : MonoBehaviour
{
    [SerializeField] private DialougeManagerr Manager;
    [SerializeField] private DialogeScrips DiaoulgeInfo;
    bool ready;
    private void OnTriggerEnter(Collider other)
    {

        if (!ready)
        {
            Manager.Sentences.Clear();
        }

        if (other.CompareTag("Player"))
        {
            Manager.StartDialouge(DiaoulgeInfo);
            ready = true;
        }
    
        
    }

    private void Update()
    {
        if (ready && Keyboard.current.oKey.wasPressedThisFrame) Manager.DisplaySentences();
        if (ready && Manager.Sentences.Count == 0) Destroy(this);
    }
}
