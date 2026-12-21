
using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] private Enemy_Controller Enum;
    [SerializeField] private Animator zombieAnimator;
    [SerializeField] AttackPlayer PlayerAttack;
    bool Chasing;
    bool Patroling;
    bool Idle;
    bool Attack;

    private void Start()
    {
       
    }


    private void Update()
    {

        Attack = PlayerAttack.attckAnim;
        PlayerAttack.attckAnim = false;
        Chasing = Enum.zombieState == Enemy_Controller.ZombieState.Chasing ? true : false;
        Patroling = Enum.zombieState == Enemy_Controller.ZombieState.Patrolling && !Idle ? true : false;
        Idle = Enum.zombieState == Enemy_Controller.ZombieState.Patrolling && !Enum.Zombie.hasPath ? true : false;

        zombieAnimator.SetBool("Idle", Idle);
        zombieAnimator.SetBool("Chasing", Chasing);
        zombieAnimator.SetBool("Patrolling", Patroling);
        zombieAnimator.SetBool("Attack", Attack);


    }



}
