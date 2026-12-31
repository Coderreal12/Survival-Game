using UnityEngine;

public class Open : MonoBehaviour
{
    
    private enum OpenDirection
    {
        OpenLeft,
        OpenRight,
        SlideIn,
        SlideOut,

    }
    
    [SerializeField] private OpenDirection openDirection;
    private int SwingLeftRightFowardBack;
    [SerializeField] private bool OpenNow;
    [SerializeField] private float TimeItTakesToFullyOpenCabinet;
    void Start() 
    {
        SetVariables();
        
    }

    // Update is called once per frame
    void Update()
    {
        OpenOrCloseCabinets();
        

    }
    private void SetVariables()
    {
        switch(openDirection)
        {
            case OpenDirection.OpenLeft:
                SwingLeftRightFowardBack = 1;
                break;
            case OpenDirection.OpenRight:
                SwingLeftRightFowardBack = -1;
                break;
            case OpenDirection.SlideIn:
                SwingLeftRightFowardBack = 1;
                break;
            case OpenDirection.SlideOut:
                SwingLeftRightFowardBack = -1;
                break;


        }
        

    }
    //For Cabinets

    private void OpenOrCloseCabinets()
    {
if (OpenNow && openDirection == OpenDirection.OpenLeft || OpenNow && openDirection == OpenDirection.OpenRight)
        {
            OpenCabinet();
        }
        else if (!OpenNow && openDirection == OpenDirection.OpenLeft || !OpenNow && openDirection == OpenDirection.OpenRight)
            {
            CloseCabinet();
        }
    }

    private void OpenCabinet()
    {
        

        transform.localRotation =  Quaternion.Slerp(transform.localRotation, Quaternion.Euler(0, 0, 90 * SwingLeftRightFowardBack), TimeItTakesToFullyOpenCabinet);
        
    }

    private void CloseCabinet()
    {
        transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.Euler(0, 0, 0), TimeItTakesToFullyOpenCabinet);
    }

    public void SwitchBool()
    {
        OpenNow = !OpenNow;
    }

}
