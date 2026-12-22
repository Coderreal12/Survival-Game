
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
    
    
    private Rigidbody tempRigid;
    
    

    private enum canGrab
    {
        Holding,
        Drop,
    }


   

    // Update is called once per frame
    void Update()
    {
        
        if(SendRaycast()  && Input.action.WasPressedThisFrame())
        {
            GetTempValues();
            SetRigidBodyToSpring();
        }

    }
    private void GetTempValues()
    {
            
            tempRigid = Hit.collider.GetComponent<Rigidbody>();
    }

    private void SetRigidBodyToSpring()
    {
        
    }


    private bool SendRaycast()
    {
        var ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * MaxDistance, Color.red);
        return Physics.Raycast(ray,out Hit, MaxDistance, GrabbleObjects);

    }

}
