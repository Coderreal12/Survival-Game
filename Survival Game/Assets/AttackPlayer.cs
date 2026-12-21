
using UnityEngine;

public class AttackPlayer : MonoBehaviour
{
    [Header("Boxcast Variables")]
    [SerializeField] private Transform boxCenter;
    [SerializeField] private Transform Zombiefoward;
    [SerializeField] private Vector3 halfExtents;
    [SerializeField] private float maxDis;

    [Header("Attack Box cast Varibales")]
    [SerializeField] private Transform handBoxCenter;
    [SerializeField] private Vector3 handHalfExtents;


    [Header("Attacking variables")]
    [SerializeField] private float attackCooldown;
    [SerializeField] private float attackDamage;
    private float time;
    private Health PlayerHealth;
    private GameObject player;
    public bool attckAnim;

    [SerializeField] private LayerMask hitLayers;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        time += Time.deltaTime;

        //Makes the boxcast to check the attack.
        player = CheckBox();
        //Attaches the Playerhealth script;
        PlayerHealth = checkAttack()? player.GetComponent<Health>() : null;
        //Checks and attacks if the conditions are met.
        AttackCooldown();




    }

    private GameObject CheckBox()
    {
        //Checks once for the collider(it does not matter which one it is).
        foreach(Collider cols in Physics.OverlapBox(boxCenter.position,halfExtents,boxCenter.rotation,LayerMask.GetMask("Player")))
        {
            return cols.gameObject;
            
        }
        return null;
    }

    public bool checkAttack() => player is null? false : true;
    private void AttackCooldown()
    {
        //this first check is to see if it should play the animation, to hit it.
       if (time >= attackCooldown && PlayerHealth is not null)
        {

            attckAnim = true;
            time = 0;

            Attack();
            
        } 

    }

    private void Attack()
    {
        //If the hand Actually TOUCHES the player THEN Remove HP from the player. 
        if (Physics.CheckBox(handBoxCenter.position, handHalfExtents, handBoxCenter.rotation, LayerMask.GetMask("Player")))
        {
            PlayerHealth.Attack(attackDamage);
            
        }
        
    }

    private void OnDrawGizmos()
    {

        Gizmos.color = Color.red;
        Gizmos.DrawCube(boxCenter.position, halfExtents);
        Gizmos.DrawCube(handBoxCenter.position, handHalfExtents);
    }


}
