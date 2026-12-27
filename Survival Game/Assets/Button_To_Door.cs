using System.Net;
using UnityEngine;

public class Button_To_Door : MonoBehaviour
{
    [SerializeField] private CheckPushed Button;
    [SerializeField] private Vector3 PushUpPerFrame;
    
     private float time;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        

        if (Button.isPushed)
        {
            Slide(1);
        }
        else
        {
            Slide(-1);
        }

        transform.position = ClampPosition();
    }

    private void Slide(int Direction)
    {
        transform.position += new Vector3(PushUpPerFrame.x,PushUpPerFrame.y * Direction, PushUpPerFrame.z);
    }

    private Vector3 ClampPosition() => new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, 2.8f, 8.5f), transform.position.z);


}
