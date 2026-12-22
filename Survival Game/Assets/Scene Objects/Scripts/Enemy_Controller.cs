

using UnityEngine;
using UnityEngine.AI;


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

    [SerializeField] private float BufferTimeMax;
    private float time;
    float Idletime;
    private Ray ray;
    
    private float StateSwitchBuffer;
    public enum ZombieState
    {
        Chasing,
        Patrolling,
    }
    public ZombieState zombieState;


    private void Start()
    {
        Zombie = gameObject.GetComponent<NavMeshAgent>();
        
        
        Idletime = Random.Range(3, 6);
        InvokeRepeating(nameof(All), 0,.2f);
        
    }

   
    private void Update()
    {
        

zombieStates();
        
    }
    

    private void All()
    {
CheckVision();
       
        StateSwitchBuffer = Mathf.Clamp(StateSwitchBuffer, 0, BufferTimeMax);
        if (StateSwitchBuffer >= BufferTimeMax)
        {
            zombieState = ZombieState.Patrolling;
        }

    }
    //Set the sight eual anles to look and then add the ones.
    private bool findPlayer(Transform Sight)
    {
        //If the raycast is not hitting something then make its distance... If it IS touching something make the raycast length the size of the orgin to the hit point.

        //Makes a Ray.

        //Makes direction from ray to player
        var dir = Player.position - Sight.position;
            //Makes the ray either equal the foward or the Player.
         ray = zombieState == ZombieState.Patrolling? new Ray(Sight.position, Sight.forward): new Ray(Sight.position,dir);

        //Gets the distance;
         Physics.Raycast(ray, out hit, MaxSight);

        if (hit.collider != null)
        {
        //Makes a temporary Float that gets the distance.
        var Actsight = Vector3.Distance(Sight.position, hit.point);

        //Draws a ray (For debugging pourposes)
        Debug.DrawRay(ray.origin, ray.direction * Actsight, Color.blue);

        
        //Returns a Raycasts for if it hits the player.
        return Physics.Raycast(ray, Actsight,LayerMask.GetMask("Player"));
        }
        
        return false;
        
    }

    private void CheckVision()
    {
        //For each Sight variables Make the player findPLayer.
        foreach (Transform sight in Sight)
        {
            
            //If the raycast sense the player then Make the Zombie Chase The player 
            if (findPlayer(sight)) 
            {
                zombieState = ZombieState.Chasing;
                StateSwitchBuffer = 0;
            }
            else
            {
                StateSwitchBuffer+= Time.deltaTime;
            }
            
                //If it does not sense the player then set it to patrolling.

                if (zombieState == ZombieState.Chasing) break;  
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

}



