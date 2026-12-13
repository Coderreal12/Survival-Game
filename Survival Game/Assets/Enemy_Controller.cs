
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_Controller : MonoBehaviour
{

    [Header("Player Variables")]
    [SerializeField] private Transform Player;
    [SerializeField] Transform zombieBody;
    [SerializeField] private List<float> sightDetails;
     
   
    //For looking: Right now I either want to have a parent that looks at it or I want to have each one save  their transfomrs at the start and add that offset to the look angle.
    [Header("RaycastVision Variables")]
    [SerializeField] private Transform[] Sight;
    [SerializeField] private Transform sightsParent;
    [SerializeField] private float MaxSight;
    private RaycastHit hit;
    private NavMeshAgent Zombie;

    

    private enum ZombieState
    {
        Chasing,
        Patrolling,

    }
    private ZombieState zombieState;


    private void Start()
    {
        Zombie = gameObject.GetComponent<NavMeshAgent>();
        zombieState = ZombieState.Patrolling;
        foreach (Transform sight in Sight)
        {
            sightDetails.Add(sight.eulerAngles.y) ;
        }
        
        

    }

   
    private void Update()
    {
        foreach(float e in sightDetails)
        {
            Debug.Log(e);
        }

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
zombieState = findPlayer(sight)? ZombieState.Chasing : ZombieState.Patrolling;
            if (zombieState == ZombieState.Chasing) break;  
               
        }
 




    }


    private void chasePlayer()
    {

        /*for (int i = 0; i < sightDetails.Capacity - 1; i++)
        {
            if (sightDetails[i] == 0f)
            {

                Sight[i].LookAt(Player.position);
                Sight[i].eulerAngles = new Vector3(0, Sight[i].eulerAngles.y, 0);
            }


        }
        */

         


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
            case ZombieState.Patrolling:

                break;

        }

    }

}
