using System.Collections.Generic;
using Unity.Mathematics;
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
    [SerializeField] private Vector3 HalfExtents;
    public List<GameObject> bullets = new List<GameObject>();
    [SerializeField] private float minBulletSpeed;
    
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
                //Makes A ray that is from the Bullet To the bullets Foward
               
                RaycastHit TempHit = Makeraycast(Bullet);
                //if (TempHit.collider != null) Debug.Log(TempHit.collider);
                killZombie(TempHit,Bullet.GetComponent<Rigidbody>());
                
        }
    }

    
    private Ray Makeray(GameObject Bullet) => new Ray(Bullet.transform.position, Bullet.transform.forward);

    
    private RaycastHit Makeraycast(GameObject Bullet)
    {
        RaycastHit TempHit;
        Physics.BoxCast(Bullet.transform.position, HalfExtents, Bullet.transform.forward, out TempHit, Bullet.transform.rotation);
        return TempHit;
    }
    private void killZombie(RaycastHit TempHit, Rigidbody Bullet)
    {
        //Debug.Log(Bullet.linearVelocity.magnitude);
if (TempHit.collider != null && TempHit.collider.CompareTag("EditorOnly") && Bullet.linearVelocity.magnitude >= minBulletSpeed)
        {
            
            TempHit.collider.GetComponentInParent<Die>().joint = TempHit.collider.GetComponent<Rigidbody>();
            TempHit.collider.GetComponentInParent<Die>().enabled = true;

            }
    }




    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (GameObject Bullet in bullets)
        {
            Gizmos.DrawCube(Bullet.transform.position, HalfExtents); 
        }
       
    }


}
