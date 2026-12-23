

using UnityEngine;
using UnityEngine.InputSystem;


public class Move_Script : MonoBehaviour
{
    [Header("Input Variables")]
    [SerializeField] private InputActionReference Movement;
    [SerializeField] private InputActionReference Sprinting;
    [SerializeField] private InputActionReference Crouching;
    private Vector2 MovingInput;
    private bool isSprinting;
    bool isCrouching;
    public bool Shouldsliding;
    [Header("Movement Variables")]
    [SerializeField] float speed;
    private Rigidbody Rigid;
    float RealSpeed;

    //For Animation They Cant use Enums :(.
    

    [Header("SphereCast")]
    [SerializeField] private Transform SphereCastPosition;
    [SerializeField] private string[] Grounds;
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
    private void Start()
    {
        Rigid = gameObject.GetComponent<Rigidbody>();
    }


    public enum PlayerMovementStates
    {
        Idle,
        Walking,
        sprinting,
        Falling,
        Sliding,

    }

   public PlayerMovementStates Playerstates;



    void Update()
    {
        SetValues();
        SetGrounded();
        shouldSlide();
        HandleJump();






    }

    private void FixedUpdate()
    {
        SetSpeed();
        HandleMove();
        SetPlayerStates();
    }

    private void SetValues()
    {
        //Setting Movement Input
        MovingInput = Movement.action.ReadValue<Vector2>();
isCrouching = Crouching.action.WasPressedThisFrame();
        isSprinting = Sprinting.action.IsPressed() && !isCrouching;
        

    }

    private void SetGrounded()
    {
        Grounded = Physics.CheckSphere(SphereCastPosition.position, Radius, LayerMask.GetMask(Grounds));

    }



    private void SetPlayerStates()
    {
        //Setting The player State
        var Moving = new Vector2(0, 0);
        //If the player's input is not zero.  //He is walking : yes               // He is idle : no
        Playerstates = MovingInput != Moving? PlayerMovementStates.Walking : PlayerMovementStates.Idle;

        //If the player is sprinting and the player is walking                          
        Playerstates = isSprinting && Playerstates is PlayerMovementStates.Walking? PlayerMovementStates.sprinting : Playerstates;

        Playerstates = Shouldsliding? PlayerMovementStates.Sliding : Playerstates;
        //If the player is NOT grounded         // Make him Fall               //Contiune any Player state is was curently 
        Playerstates = !Grounded? Playerstates = PlayerMovementStates.Falling : Playerstates;
        


    }
    private void shouldSlide()
    {
        if (isCrouching && Rigid.linearVelocity.magnitude >= SpeedForSliding) Shouldsliding = true;
        
    }
    private void Slide()
    {

        Rigid.AddForce(transform.forward * RealSpeed);
        Shouldsliding = Rigid.linearVelocity.magnitude >= SlideSpeedEnd;

    } 
    private void HandleMove()
    {
        
        
        switch(Playerstates)
        {
            case PlayerMovementStates.Idle or PlayerMovementStates.Walking or PlayerMovementStates.sprinting:
                Walk();
                break;

            case PlayerMovementStates.Falling:
                Fall();
                break;

            case PlayerMovementStates.Sliding:
                Slide();
                    break;
                
        }


       
         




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
            

                

        }




  
    }


    private void HandleJump()
    {
        if (Playerstates is not PlayerMovementStates.Falling) Jump();
    }




    private void Walk()
    {
        Rigid.linearDamping = 10f;
        Rigid.AddRelativeForce(MovingInput.x * RealSpeed, 0, MovingInput.y * RealSpeed);
        
        
    }

    private void Fall()
    {
        Rigid.linearDamping = 0f;
        Rigid.AddRelativeForce(MovingInput.x * RealSpeed, 0, MovingInput.y * RealSpeed);
     
    }

    private void Jump()
    {
        if (JumpButton.action.WasPressedThisFrame() && Grounded) Rigid.AddRelativeForce(0, JumpForce, 0);
        
        
    }
    public PlayerMovementStates giveState() => Playerstates;

}
