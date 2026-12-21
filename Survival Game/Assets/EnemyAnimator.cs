
using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] private Enemy_Controller Enum;
    bool Chasing;
    bool Patroling;
    bool Idle;



    [SerializeField] private Animator zombieAnimator;

    private void Start()
    {
        
    }


    private void Update()
    {
       
        Chasing = Enum.zombieState == Enemy_Controller.ZombieState.Chasing ? true : false;
        Patroling = Enum.zombieState == Enemy_Controller.ZombieState.Patrolling && !Idle ? true : false;
        Idle = Enum.zombieState == Enemy_Controller.ZombieState.Patrolling && !Enum.Zombie.hasPath ? true : false;

        zombieAnimator.SetBool("Idle", Idle);
        zombieAnimator.SetBool("Chasing", Chasing);
        zombieAnimator.SetBool("Patrolling", Patroling);



    }



}
