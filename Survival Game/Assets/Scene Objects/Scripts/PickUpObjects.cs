
using UnityEngine;
using UnityEngine.InputSystem;

public class PickUpObjects : MonoBehaviour
{
    RaycastHit Hit;
    [Header("Raycast Variables")]
    [SerializeField] private float MaxDistance;
    [SerializeField] private LayerMask GrabbleObjects;


    [Header("Holding Variables")]
    [SerializeField] private Transform Holding;
    [SerializeField] private InputActionReference Input;
    [SerializeField] private float HoldingForce;
    private Transform tempTransform; 
    private Rigidbody tempRigid;
    
    

    private enum canGrab
    {

        Holding,
        Checking,
    }


   canGrab GrabbingState;

    private void Start()
    {
      GrabbingState = canGrab.Checking;  
    }
    void Update()
    {
        
        StatesManager();
    }

    private void StatesManager()
    {
        switch(GrabbingState)
        {
            case canGrab.Holding:
               
                WhileHolding();
               break;
            case canGrab.Checking:
                CheckStates();
                break;
        }
    }
    private void CheckStates()
    {
        if(SendRaycast()  && Input.action.WasPressedThisFrame())
        {
            GetTempValues();
            GrabbingState = canGrab.Holding;
        }
    }

    private void GetTempValues()
    {
                        tempRigid = Hit.collider.GetComponent<Rigidbody>();
        tempTransform = Hit.collider.GetComponent<Transform>();
    }

  


    private bool SendRaycast()
    {
        var ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * MaxDistance, Color.red);
        return Physics.Raycast(ray,out Hit, MaxDistance, GrabbleObjects);
    }

    private void WhileHolding()
    {
        if (Input.action.WasPressedThisFrame())
        {
            SetEverythingNull();
        }
        else
        {
            tempRigid.useGravity = false;
            var direction = Holding.position - tempTransform.position;
            if (Hit.collider.CompareTag("Zombie")) tempRigid.AddForce(direction * HoldingForce * 3 - tempRigid.linearVelocity * 45f);
            else tempRigid.AddForce(direction * HoldingForce - tempRigid.linearVelocity * 22f);
            tempRigid.angularDamping = 5f;
                        
        }
        
        
    }


    private void SetEverythingNull()
    {
        tempRigid.useGravity = true;
        tempRigid.angularDamping = 0f;
        tempRigid = null;
        tempTransform = null;
        GrabbingState = canGrab.Checking;
        
    }

}
