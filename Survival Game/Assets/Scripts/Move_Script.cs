

using UnityEngine;
using UnityEngine.InputSystem;


public class Move_Script : MonoBehaviour
{
    [Header("Input Variables")]
    [SerializeField] private InputActionReference Movement;
    [SerializeField] private InputActionReference Sprinting;
    private Vector2 MovingInput;
    private bool isSprinting;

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
        Playerstates = MovingInput != Moving? PlayerMovementStates.Walking : PlayerMovementStates.Idle;
        Playerstates = isSprinting && Playerstates is PlayerMovementStates.Walking ? PlayerMovementStates.sprinting : Playerstates;
        Playerstates = !Grounded ? Playerstates = PlayerMovementStates.Falling : Playerstates;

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
