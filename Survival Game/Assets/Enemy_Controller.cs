

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;

public class Enemy_Controller : MonoBehaviour
{

    [Header("Player Variables")]
    [SerializeField] private Transform Player;
    [SerializeField] Transform zombieBody;

    private Vector3 MoveTo;

    //For looking: Right now I either want to have a parent that looks at it or I want to have each one save  their transfomrs at the start and add that offset to the look angle.
    [Header("RaycastVision Variables")]
    [SerializeField] private Transform[] Sight;
    [SerializeField] private Transform sightsParent;
    [SerializeField] private float MaxSight;
    private RaycastHit hit;
    public NavMeshAgent Zombie;


    private float time;
    float Idletime;

    public enum ZombieState
    {
        Chasing,
        Patrolling,
        Idle,
    }
    public ZombieState zombieState;


    private void Start()
    {
        Zombie = gameObject.GetComponent<NavMeshAgent>();
        zombieState = ZombieState.Idle;

        Idletime = Random.Range(3, 6);

    }

   
    private void Update()
    {
        

zombieStates();
        CheckVision();


       
       

        
       



    }
    //Set the sight eual anles to look and then add the ones.
    private bool findPlayer(Transform Sight)
    {
        //If the raycast is not hitting something then make its distance... If it IS touching something make the raycast length the size of the orgin to the hit point.
        var ray = new Ray(Sight.position, Sight.forward);

         Physics.Raycast(ray, out hit, MaxSight);
        var Actsight = hit.collider != null ? Vector3.Distance(Sight.position, hit.point) : MaxSight;


        Debug.DrawRay(ray.origin, ray.direction * Actsight, Color.blue);

        
        
        return Physics.Raycast(ray, Actsight,LayerMask.GetMask("Player"));
        
    }

    private void CheckVision()
    {
        //For each Sight variables Make the player findPLayer.
 foreach (Transform sight in Sight)
        {
            var touching = false;
             if (findPlayer(sight))
            {
                zombieState = ZombieState.Chasing;
                touching = true;
            }

            else if (!touching && zombieState == ZombieState.Chasing)
            {
                zombieState = ZombieState.Idle;
                
            }

                if (zombieState == ZombieState.Chasing) break;  
               
        }
 




    }


    private void chasePlayer()
    {
        time = 0;
        Idletime = Random.Range(3, 6);


        zombieBody.LookAt(Player.position);
        zombieBody.eulerAngles = new Vector3(0, zombieBody.eulerAngles.y, 0);
        Zombie.SetDestination(Player.position);


    }

    private void zombieStates()
    {
        switch (zombieState)
        {
            case ZombieState.Chasing:
                chasePlayer();
                break;
            case ZombieState.Idle:
                Idle();
                break;
            case ZombieState.Patrolling:
                Patroll();
                
                break;

        }

       
    }
    
private void Idle()
{
        
        time += Time.deltaTime;
       
        if (time >= Idletime)
        {
            zombieState = ZombieState.Patrolling;
            
        }

       

}

private void Patroll()
    {
        Zombie.SetDestination(GetPOS());
        time = 0;
        zombieState = ZombieState.Idle;
        
    }

    //Alternative make a game object parented to anotherobject and spin it aroun in a cirlce and set the foward distance and the eualar angles of the circle and make the 
    private Vector3 GetPOS() => transform.position + new Vector3(Random.Range(-6, 6), 0, Random.Range(-6, 6)); 

}



