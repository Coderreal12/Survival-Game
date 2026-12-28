



using UnityEngine;
using UnityEngine.AI;



public class Enemy_Controller : MonoBehaviour
{
    [SerializeField] bool isStatic;
    [Header("Player Variables")]
    [SerializeField] private Transform Player;
    [SerializeField] Transform zombieBody;
    [SerializeField] private Move_Script PlayerScript;
    [SerializeField] private float MinLook;
    [SerializeField] private float MaxLook;
    private Vector3 MoveTo;

    //For looking: Right now I either want to have a parent that looks at it or I want to have each one save  their transfomrs at the start and add that offset to the look angle.
    [Header("RaycastVision Variables")]
    [SerializeField] private Transform Sight;
    [SerializeField] private Transform sightsParent;
    [SerializeField] private float MaxSight;
    [SerializeField] private Transform SphereCheck;
    [SerializeField] private float Radius;
    [SerializeField] private float LowerRadius;
    [SerializeField] private LayerMask AllLayermasks;
    [SerializeField] private Transform sightforangles;
    private RaycastHit hit;
    public NavMeshAgent Zombie;

    [SerializeField] private float BufferTimeMax;
    private float time;
    float Idletime;
    private Ray ray;

    private float StateSwitchBuffer;
    public enum ZombieState
    {
        Chasing,
        Patrolling,
        isStatic,
    }
    public ZombieState zombieState;


    private void Start()
    {
        Zombie = gameObject.GetComponent<NavMeshAgent>();


        Idletime = Random.Range(3, 6);
        InvokeRepeating(nameof(All), 0, .2f);

    }


    private void Update()
    {

        SetRadius();
        zombieStates();

    }
    private void SetRadius()
    {
        switch(PlayerScript.giveState())
        {
            case Move_Script.PlayerMovementStates.Idle:
                MaxLook = 90;
                MinLook = -90;
                break;
            case Move_Script.PlayerMovementStates.Walking:
                MaxLook = 115;
                MinLook = -115;
                break;
            case Move_Script.PlayerMovementStates.sprinting:
                MaxLook = 180;
                MinLook = -180;
                break;
            case Move_Script.PlayerMovementStates.Crouching:
                MaxLook = 45;
                MinLook = -45;
                    break;
            default:
               
                    break;
        }
    }
   
    private void All()
    {
CheckVision();
       
        StateSwitchBuffer = Mathf.Clamp(StateSwitchBuffer, 0, BufferTimeMax);
        if (StateSwitchBuffer >= BufferTimeMax)
        {
            zombieState = ZombieState.Patrolling;
        }
        if (isStatic == true)
        {
            zombieState = ZombieState.isStatic;
        }
    }
    //Set the sight eual anles to look and then add the ones.
    


    private bool Checkray()
    {
        RaycastHit Hit;
        //If you REALLY wnat to add multiplayer then figure out how to make spherecast out a hit.
        var direction = Player.position - Sight.position;
        var ray = new Ray(Sight.position, direction);

        Physics.Raycast(ray, out Hit, MaxSight,AllLayermasks,QueryTriggerInteraction.Ignore);
        var distance = Vector3.Distance(Sight.position, Hit.point);

        //Debug.Log(distance);

       // Debug.DrawRay(ray.origin, ray.direction * distance,Color.red);

        if ( Physics.Raycast(ray, distance, LayerMask.GetMask("Player")) || Physics.CheckSphere(Sight.position, LowerRadius, LayerMask.GetMask("Player")) && FindAngles()) return true;
        return false;
    }

    private bool FindAngles()
    {
        sightforangles.LookAt(Player.position);

        if (sightforangles.eulerAngles.y >= MaxLook || sightforangles.eulerAngles.y <= MinLook) return false;
        return true;
        
    }    

    private void CheckVision()
    {
        var Sphere = Physics.CheckSphere(SphereCheck.position, Radius, LayerMask.GetMask("Player"));
        //For each Sight variables Make the player findPLayer.
            //If the raycast sense the player then Make the Zombie Chase The player 
            if (Sphere && Checkray()) 
            {
                zombieState = ZombieState.Chasing;
                StateSwitchBuffer = 0;
            }
            else
            {
                StateSwitchBuffer+= Time.deltaTime;
            }
    }
    private void zombieStates()
    {
        switch (zombieState)
        {
            case ZombieState.Chasing:
                chasePlayer();
                Zombie.stoppingDistance = 1.5f;
                break;

            case ZombieState.Patrolling:
                Zombie.stoppingDistance = 0;
                Patroll();
                break;
            case ZombieState.isStatic:
                if(Checkray())
                {
                   
                    zombieState = ZombieState.Chasing;
                    isStatic = false;
                }
                break;
        }

       
    }
private void chasePlayer()
    {

        Zombie.SetDestination(Player.position);
        
    }



private void Patroll()
    {
        
        time += Time.deltaTime;
        //idle = true;
        if (time >= Idletime)
        {
            Idletime = Random.Range(3, 6);
            Zombie.SetDestination(GetPOS());
        time = 0;
            //idle = false;
        }


        //If this doesnt work then when it is at its point mainual stop it.
        //Debug.Log(Zombie.hasPath);
        
    }

    //Alternative make a game object parented to anotherobject and spin it aroun in a cirlce and set the foward distance and the eualar angles of the circle and make the 
    private Vector3 GetPOS() => transform.position + new Vector3(Random.Range(-6, 6), 0, Random.Range(-6, 6));
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        
    }
}



