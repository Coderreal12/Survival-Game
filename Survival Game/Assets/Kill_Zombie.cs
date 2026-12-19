using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class Kill_Zombie : MonoBehaviour
{

    [Header("Turn Off Variable")]
    [SerializeField] private EnemyAnimator Animator;
    [SerializeField] private NavMeshAgent zombieAgent;
    [SerializeField] private Enemy_Controller Controller;


    [SerializeField] private Rigidbody joint;
    [SerializeField] private Vector3 testForce;

    private Shoot_Weapon weaponShoot;

    [Header("Raycast variables")]
    [SerializeField] private float MaxDistance;
    public List<GameObject> bullets = new List<GameObject>();
   
    
    // TODO: Make a Script that Gets the foward of the bullet, Makes a raycast from that foward, And then detect if it hit that target, if it did get that game object and then add a force to its rigidbody after setting the animator to 0 aswell as the angent and the controller. 
    void Start()
    {
        weaponShoot = gameObject.GetComponent<Shoot_Weapon>();
    }

    // Update is called once per frame
    void Update()
    {

       // AddBullet();

        setRaycastForEachBullet();

        

    }


    

    private void setRaycastForEachBullet()
    {
        //if The count of the list is 
   
foreach (GameObject Bullet in bullets)
        {
                
                Ray ray = Makeray(Bullet);
                RaycastHit TempHit = Makeraycast(ray);
                killZombie(TempHit);
                Debug.DrawRay(ray.origin, ray.direction * MaxDistance, Color.red);
        }
    }

    
    private Ray Makeray(GameObject Bullet) => new Ray(Bullet.transform.position, Bullet.transform.forward);

    
    private RaycastHit Makeraycast(Ray ray)
    {
        RaycastHit TempHit;
        Physics.Raycast(ray, out TempHit, MaxDistance);
        return TempHit;
    }
    private void killZombie(RaycastHit TempHit)
    {
if (TempHit.collider != null && TempHit.collider.CompareTag("EditorOnly"))
            {
                
            }
    }

    





}
