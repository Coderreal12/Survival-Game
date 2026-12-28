using UnityEngine;
using UnityEngine.InputSystem;

public class TriggerDialougeAtHItbox : MonoBehaviour
{
    [SerializeField] private DialougeManagerr Manager;
    [SerializeField] private DialogeScrips DiaoulgeInfo;
    [SerializeField] private InputActionReference DialougeMoveOn;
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
        if (ready && DialougeMoveOn.action.WasPressedThisFrame()) Manager.DisplaySentences();
        if (ready && Manager.Sentences.Count == 0) Destroy(this);
    }
}
