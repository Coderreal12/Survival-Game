using UnityEngine;
using UnityEngine.InputSystem;
public class AddDialougeAtButton : MonoBehaviour
{
    [SerializeField] private CheckPushed Button;
    [SerializeField] private DialougeManagerr Manager;
    [SerializeField] private DialogeScrips Sentence;
    [SerializeField] private InputActionReference DialougeMoveOn;
    //bool Press;
    float TimesPressed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Button.isPushed && TimesPressed == 0)
        {
            TimesPressed++;
            //Press = true;
            Manager.Sentences.Clear();
            Manager.StartDialouge(Sentence);
            
        }

        if (TimesPressed >= 0 && DialougeMoveOn.action.WasPressedThisFrame()) Manager.DisplaySentences();





    }
}
