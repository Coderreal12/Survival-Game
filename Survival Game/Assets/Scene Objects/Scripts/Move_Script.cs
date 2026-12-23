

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

    PlayerMovementStates Playerstates;



    void Update()
    {
        SetValues();
        SetGrounded();
        SetSpeed();
        HandleJump();






    }

    private void FixedUpdate()
    {
        HandleMove();
        SetPlayerStates();
    }

    private void SetValues()
    {
        //Setting Movement Input
        MovingInput = Movement.action.ReadValue<Vector2>();
        isSprinting = Sprinting.action.IsPressed();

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
        Playerstates = isSprinting && Playerstates is PlayerMovementStates.Walking ? PlayerMovementStates.sprinting : Playerstates;


        //If the player is NOT grounded         // Make him Fall               //Contiune any Player state is was curently 
        Playerstates = !Grounded? Playerstates = PlayerMovementStates.Falling : Playerstates;
        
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
                 

                

        }




  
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
                //Slide()
                    break;
                
        }


        //If On the ground And Walking, Sprinting, or idling:
        if (Playerstates is not PlayerMovementStates.Falling)
        {
            Walk();
            
        }
        //If Not on the ground Then
        else
        {
            Fall();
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
