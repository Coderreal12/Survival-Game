

using Unity.Collections.LowLevel.Unsafe;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class Move_Script : MonoBehaviour
{
    [Header("Input Variables")]
    [SerializeField] private InputActionReference Movement;
    [SerializeField] private InputActionReference Sprinting;
    [SerializeField] private InputActionReference Crouching;
    private Vector2 MovingInput;



    [Header("Movement Variables")]
    [SerializeField] float speed;
    private Rigidbody Rigid;
    float RealSpeed;

    //For Animation They Cant use Enums :(.
    
    
    bool LeftControl;

    [Header("SphereCast")]
    [SerializeField] private Transform SphereCastPosition;
    [SerializeField] private LayerMask Grounds;
    [SerializeField] private float Radius;
    bool Grounded;

    [Header("Jumping")]
    [SerializeField] private float AirSlowDownSpeed;
    [SerializeField] private float JumpForce;
    [SerializeField] private InputActionReference JumpButton;
    [SerializeField] private Vector3 BeforeVelo;
    [SerializeField] private float MaxSpeed;

    [Header("Sliding")]
    [SerializeField] private float SpeedForSliding;
    [SerializeField] private float SlideSpeedEnd;
    [SerializeField] private float SlowDownValues;
    [SerializeField] private CapsuleCollider SlidingCollider;
    [SerializeField] private CapsuleCollider NormalCollider;
    [SerializeField] private Transform slideUpCheck;
    [SerializeField] private float SlideUpCheckRaycastDistance;
    [SerializeField] private LayerMask SlideUpCheckLayerMask;
    [Header("Camera Drop Variables")]
    [SerializeField] private Transform firstPersonPackage;
    float cameraDrop;
    [SerializeField] private float MaxDrop;
    [SerializeField] private float MinDrop;
    [SerializeField] private float dropSpeed;


    [SerializeField] private bool Walking;
    [SerializeField] private bool isSprinting;
    [SerializeField] bool shouldSlide;
    [SerializeField] bool ShouldCrouch;



    public enum CrawlingStates
    {
        NotCrawling,
        Crawling,
        CrawlingIdle,
    }
    public CrawlingStates crawlingStates;


    public enum PlayerMovementStates
    {
        Idle,
        Walking,
        sprinting,
        Falling,
        Sliding,
        Crouching,
    }
    private void Start()
    {
        Rigid = gameObject.GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        SetSpeed();
        HandleMove();
        MoveCamera();
       
    }


    public PlayerMovementStates Playerstates;


    private void SetGrounded()
    {
        Grounded = Physics.CheckSphere(SphereCastPosition.position, Radius, Grounds);

    }

    void Update()
    {
        
        SetValues();
        SetGrounded();
        Playerstates = SetPlayerStates();
        HandleJump();
        SetCrouchingStates();

        setBools();
        CheckUncrouch();


        

    }
    private void SetValues()
    {
        //Setting Movement Input
        MovingInput = Movement.action.ReadValue<Vector2>();
        LeftControl = Crouching.action.WasPressedThisFrame();
        isSprinting = Sprinting.action.IsPressed();

        if (LeftControl && Rigid.linearVelocity.magnitude >= SpeedForSliding) shouldSlide = true;
        else if (LeftControl) ShouldCrouch = true;

        if (Playerstates == PlayerMovementStates.Sliding)
        {
            shouldSlide = Rigid.linearVelocity.magnitude >= SlideSpeedEnd;
            if (JumpButton.action.WasPressedThisFrame())
            {
                Playerstates = PlayerMovementStates.Idle;
                ShouldCrouch = false;
shouldSlide = false ;
            }

            
            if (!shouldSlide) ShouldCrouch = true;
        }
        if (Playerstates == PlayerMovementStates.Crouching)
        {
            if (Crouching.action.WasPressedThisFrame() && CheckUncrouch())
            {
                ShouldCrouch = true;
            }
            else if (Crouching.action.WasPressedThisFrame())
            {
                ShouldCrouch = false;
            }
        }
    }


    private bool CheckUncrouch()
    {
        RaycastHit hit;
        Ray ray = new Ray(slideUpCheck.position, Vector3.up);


        Physics.Raycast(ray,out hit, SlideUpCheckRaycastDistance, SlideUpCheckLayerMask);

        Debug.DrawRay(ray.origin, ray.direction * SlideUpCheckRaycastDistance, Color.red);

        return hit.collider;
    }


    private void HandleJump()
    {
        if (Playerstates is not PlayerMovementStates.Falling) Jump();
    }


    private void setBools()
    {
        var Moving = new Vector2(0, 0);
        Walking = MovingInput != Moving;




    }


    private PlayerMovementStates SetPlayerStates()
    {

        //If player is not Grounded 
if (!Grounded)
        {
            return PlayerMovementStates.Falling;
        }
//If the player is NOT sliding and should Crouch
if (!shouldSlide && ShouldCrouch)
        {
            return  PlayerMovementStates.Crouching;
        }
//If the player is sliding
 if (shouldSlide)
        {
            return PlayerMovementStates.Sliding;
        }
//If the player is walking and sprinting
if (Walking && isSprinting)
        {
            return PlayerMovementStates.sprinting;
        }
//If the player is just walking
 if (Walking)
        {
            return PlayerMovementStates.Walking;
        }

            return PlayerMovementStates.Idle;
        
//If you shouldnt slide but should Crouch then set it to crouch.
    }
    
    private void SetCrouchingStates()
    {
        var Moving = new Vector2(0, 0);
        if (Playerstates == PlayerMovementStates.Crouching)
        {
            if (MovingInput != Moving)
            {

                crawlingStates = CrawlingStates.Crawling;
            }
            else
            {
                crawlingStates = CrawlingStates.CrawlingIdle;
            }
            
                

            
        }
        else
        {
            crawlingStates = CrawlingStates.NotCrawling;
        }
    }

    private void HandleMove()
    {


        switch (Playerstates)
        {
            case PlayerMovementStates.Idle or PlayerMovementStates.Walking or PlayerMovementStates.sprinting:
                Walk();
                break;

            case PlayerMovementStates.Falling:
                Fall();
                break;
            case PlayerMovementStates.Crouching:
                Crouch();
                break;
            case PlayerMovementStates.Sliding:
                Slide();
                break;

        }
    }
    private void Walk()
    {
        Rigid.linearDamping = 10f;
        Rigid.AddRelativeForce(MovingInput.x * RealSpeed, 0, MovingInput.y * RealSpeed);
        
        NormalCollider.enabled = true;
        SlidingCollider.enabled = false;
    }

    private void Fall()
    {
        Rigid.linearDamping = 0f;
        Rigid.AddRelativeForce(MovingInput.x * RealSpeed, 0, MovingInput.y * RealSpeed);
        NormalCollider.enabled = true;
        SlidingCollider.enabled = false;

    }
    private void Crouch()
    {
        Rigid.linearDamping = 10f;
        Rigid.AddRelativeForce(MovingInput.x * RealSpeed, 0, MovingInput.y * RealSpeed);
        NormalCollider.enabled = false;
        SlidingCollider.enabled = true;
        
    }
    private void Jump()
    {
        if (JumpButton.action.WasPressedThisFrame() && Grounded) Rigid.AddRelativeForce(0, JumpForce, 0,ForceMode.Impulse);
        
        
    }
        private void Slide()
    {
       
        Rigid.AddForce(transform.forward * RealSpeed);
        
        
        NormalCollider.enabled = false;
        SlidingCollider.enabled = true;

    }  
    private void MoveCamera()
    {
        cameraDrop = Playerstates == PlayerMovementStates.Sliding || Playerstates == PlayerMovementStates.Crouching? -1 * dropSpeed : dropSpeed;
        firstPersonPackage.transform.localPosition += new Vector3(0, cameraDrop, 0);
        firstPersonPackage.transform.localPosition = new Vector3(
            //X
            firstPersonPackage.transform.localPosition.x, 
            //Y
            Mathf.Clamp(firstPersonPackage.transform.localPosition.y, MinDrop, MaxDrop),
            //Z
            firstPersonPackage.transform.localPosition.z

            );
    }

   



    
    
 
    
    private void SetSpeed()
    {
        //Sets Speed Of Player Based Off Of State of movment


        switch(Playerstates)
        {
            case PlayerMovementStates.Idle:
                RealSpeed = 0;
                break;
            case PlayerMovementStates.Walking:
                RealSpeed = speed;
                break;
            case PlayerMovementStates.sprinting:
                RealSpeed = speed * 2;
                break;
            case PlayerMovementStates.Falling:
                RealSpeed = speed * AirSlowDownSpeed;
                    break;
            case PlayerMovementStates.Sliding:
                RealSpeed /= SlowDownValues;
                    break;
            case PlayerMovementStates.Crouching:
                RealSpeed = speed / 2;
                break;
        }




  
    }


    




    
    public PlayerMovementStates giveState() => Playerstates;

}
