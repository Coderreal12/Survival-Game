
using UnityEngine;
using UnityEngine.AI;

public class Die : MonoBehaviour
{
    [Header("Turn Off Variable")]
    [SerializeField] private EnemyAnimator Animator;
    [SerializeField] private NavMeshAgent zombieAgent;
    [SerializeField] private Enemy_Controller Controller;
    [SerializeField] private Animator zombieAnimator;
    public Rigidbody joint;
    [SerializeField] private Rigidbody[] Colliders;
    [SerializeField] private Vector3 BulletForce;
    [SerializeField] private float Mass;

    //To do; create a box cast.get the hit point of where the nearest box cast hit.  If the distance is too high then dont add the force;


    void Start()
    {
        Animator.enabled = false;
        zombieAgent.enabled = false;
        Controller.enabled = false;
        zombieAnimator.enabled = false;

        foreach(Rigidbody col in Colliders)
        {
            col.mass = Mass;
            col.isKinematic = false;
        }

        
    }

    // Update is called once per frame
    void Update()
    {



    }

    private void OnDrawGizmos()
    {
        
    }


}
