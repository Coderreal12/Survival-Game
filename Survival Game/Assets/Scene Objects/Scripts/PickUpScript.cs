



using UnityEngine;

using UnityEngine.InputSystem;


public class PickUpScript : MonoBehaviour
{
    [Header("Animations ")]
    [SerializeField] private Transform hint;
   

    [Header("Input Systems")]
    [SerializeField] private InputActionReference pickUp;

    [Header("Raycasts")]
    [SerializeField] private float MaxDistance;
    [SerializeField] private LayerMask Weapons;

    [Header("Transforms")]
    [SerializeField] private Transform GrabPoint;
    
    //PickUp Variables
    private Transform tempTransform;
    private Rigidbody tempRigidBody;
    private RaycastHit Hit;
    private Collider[] tempColliders;
    Vector3 startPos;

    public enum weaponState
        {
                HasItemEquiped,
                ProcessOfGrabbing,
                DoesNotHaveItemEquiped,


        }

    private weaponState CharState;
    private void Start()
    {
        
        CharState = weaponState.DoesNotHaveItemEquiped; 
    }


    private void Update()
    {
        
        CheckPick();
        doActions();
    }

   private void  CheckPick()
    {
        Ray ray =  Makeray();
        //Debug.DrawRay(ray.origin, ray.direction + Camera.main.transform.forward * MaxDistance, Color.red);
            CharState = pickUp.action.WasPressedThisFrame() && Physics.Raycast(ray, out Hit, MaxDistance, Weapons) ? weaponState.ProcessOfGrabbing : CharState;
        
    }

    private void doActions()
    {
        switch(CharState)
        {
            case weaponState.DoesNotHaveItemEquiped:
                    break;
            case weaponState.ProcessOfGrabbing:
                GrabObject();
                
                break;
            case weaponState.HasItemEquiped:
                Holding();
                
                break;


        }
    }

    Ray Makeray() =>    Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));
 
  


    private void GrabObject()
    {
        
        
        //Getting Variables
        tempTransform = Hit.collider.GetComponent<Transform>();
        tempRigidBody = Hit.collider.GetComponent<Rigidbody>();
        tempColliders = Hit.collider.GetComponents<Collider>();
         
        //Settting Coliders to Triggers
        foreach(Collider col in tempColliders)
            {
            col.isTrigger = true;
        }

        //Setting the Guns Parent To the Grab Points Location
        tempTransform.SetParent(GrabPoint);
        //Setting Angles to 0/ Changing the position To the designated postion.
        tempTransform.localEulerAngles = new Vector3(0, 0, 0);
        tempTransform.localPosition = new Vector3(0, -.8f, 0);

        //Setting the Rigid Body To Not have physics.
        tempRigidBody.isKinematic = true;

        
//Animation: Setting the Hand Postion to the Grabpoint Postion Making The Arms/Elbows/Shoulder parents Of it



CharState = weaponState.HasItemEquiped;

      //  Shoulder.localPosition = new Vector3(-0.0710000023f, -0.105999999f, -0.862999976f);
    }

    private void Holding()
    {
        
        hint.position = GrabPoint.position;

        if (pickUp.action.WasPressedThisFrame())
        {
            Release();
            
        }

    }
    private void Release()
    {
       
        foreach (Collider col in tempColliders)
        {
            col.isTrigger = false ;
        }
        tempColliders = null;
        
        tempTransform.SetParent(null);
        tempRigidBody.isKinematic = false;
        tempTransform = null;
        tempRigidBody = null;
        CharState = weaponState.DoesNotHaveItemEquiped;
        
        

    }

    public weaponState Show() => CharState;

    public Object_Data GiveDetails() => Hit.collider.GetComponent<Object_Data>();

    public weaponState giveState() => CharState;

}
