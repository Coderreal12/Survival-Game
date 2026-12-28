using System.Net;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Button_To_Door : MonoBehaviour
{
    [SerializeField] private CheckPushed[] Button;
    [SerializeField] private Vector3 PushUpPerFrame;
    private bool PressThisFrame;
    private Rigidbody Rigid;
    void Start()
    {
        Rigid = gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        foreach(CheckPushed Script in Button)
        {
if (Script.isPushed)
        {

                PressThisFrame = true;
                break;
        }
        else
        {

                PressThisFrame = false;
        }
        }

        Debug.Log(PressThisFrame);

        Slide(PressThisFrame ? 1 : -1);
    }
    
    private void Slide(int Direction)
    {
        Rigid.linearVelocity = new Vector3(0, 0, 0);
        Rigid.AddForce(PushUpPerFrame.x, PushUpPerFrame.y * Direction, PushUpPerFrame.z);
    }

    

}
