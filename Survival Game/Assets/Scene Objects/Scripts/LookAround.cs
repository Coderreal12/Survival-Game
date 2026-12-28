




using UnityEngine;
using UnityEngine.InputSystem;


public class LookAround : MonoBehaviour
{
    [Header("Positions")]
    [SerializeField] private Transform firstPersonPos;
    [SerializeField] private Transform thirdPersonShiftPos;
    


    [Header("Input")]
    [SerializeField] private InputActionReference Mouse;
    [SerializeField] private InputActionReference LockButton;
    [SerializeField] private InputActionReference MouseState;
    [SerializeField] private Vector2 MouseLook;

    


    [SerializeField] private float xMax;
    [SerializeField] private float xMin;

    [Header("Variables")]
    [SerializeField] private float Senstivity;
    private float Y;
    private float X;
    private bool isLocked = true;
    private int Mode;
    [Header("Rotations")]
    [SerializeField] private Transform Player;
    bool SwitchCam;

    private enum MouseMode
    {
        firstPerson,
        thirdPersonShift,
        


    }

    MouseMode[] eachMode = new MouseMode[] { MouseMode.firstPerson, MouseMode.thirdPersonShift };
    MouseMode actualMode;



    //TODO: IF a key is true, set actualMode to 1 if it is false set Actual mode to 0 simple!



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    
    



    // Update is called once per frame
    void Update()
    {
        
        MouseLook = Mouse.action.ReadValue<Vector2>();

        GetCameraState();

        ChangeViewPoint();

        

        CheckMouseState();
        
        
    }

    //Changes the viewPoint Of the Camera(Whichever Mode it is in)
    private void ChangeViewPoint()
    {
        switch (actualMode)
        {
            case MouseMode.firstPerson:
                CameraPosition(firstPersonPos);
                Camera.main.transform.position = firstPersonPos.position;
                
                
                break;
                
            case MouseMode.thirdPersonShift:

                Camera.main.transform.position = thirdPersonShiftPos.position;
                CameraPosition(firstPersonPos);
                break;
        }
    }
    
    

    
    private void CameraPosition(Transform ViewMods)
    {

        InputValues();

        

        ViewMods.eulerAngles = new Vector3(X * Senstivity * -1f, Y * Senstivity , 0);

        //Might have to make something Local.
        
        Player.transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);



    }
    private void InputValues()
    {
    Y += MouseLook.x;
        X += MouseLook.y;
        //Camera.main.transform.eulerAngles = new Vector3(Mathf.Clamp( Camera.main.transform.eulerAngles.x,xMin,xMax), Camera.main.transform.eulerAngles.y, Camera.main.transform.eulerAngles.z);
        X = Mathf.Clamp(X, xMin, xMax);
    }


    private void CheckMouseState()
    {
        isLocked = LockButton.action.WasPressedThisFrame()? !isLocked : isLocked;
        Cursor.lockState = isLocked? CursorLockMode.Locked : CursorLockMode.None;
       
    }

        private void GetCameraState()
    {
       


        Mode = MouseState.action.WasPressedThisFrame()? Mode + 1  : Mode;
        Mode = Mode > 1 ? 0 : Mode;
        Mode = Mode < 0 ? 2 : Mode;

        actualMode = eachMode[Mode];
       



    }

    public void AdjustSenstivity(float Adjust)
    {
        Senstivity = Adjust;
    }

}
