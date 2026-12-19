

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot_Weapon : MonoBehaviour
{
    //Scripts
    private PickUpScript Holding;
    private WeaponScript data;
    private Kill_Zombie killScript;
    //Strings
    private string gunType;

    //GameObjects
    private GameObject tempGame;
    //Floats
    private float time;
    private float Damage;
    private float shootSpeed;

    //Vector3's
    private Vector3 hitPoint;
    private RaycastHit hit;

    [Header("Bullet Information")]
    [SerializeField] private GameObject Bullet;
    [SerializeField] private Transform grabPoint;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float BulletSpeed;
    [SerializeField] private Transform fowardDirection;
    [Header("Input")]
    [SerializeField] private InputActionReference fireButton;


    bool isNull;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Holding = gameObject.GetComponent<PickUpScript>();
        killScript = gameObject.GetComponent<Kill_Zombie>();
    }

    // Update is called once per frame
    void Update()
    {
        
        
        //if the Playerstatte has an item equiped
        if (Holding.Show() == PickUpScript.weaponState.HasItemEquiped) Shoot();

    }

    private void Shoot()
    {
        time += Time.deltaTime;
        GetDetails();
        if (fireButton.action.IsPressed() && time >= shootSpeed) Fire();
            




    }

    private void Fire()
    {
        getRaycastPoint();

        var dir = Camera.main.transform.forward;
        if (hit.collider != null)
        {
            hitPoint = hit.point;
            isNull = true;
        }
        else
        {
            hitPoint = fowardDirection.forward.normalized;
            isNull = false;
        }

        //if this doesnt work then set it later to debug.
        //also maybe add a bool becasue it subtracts tpo find the foward sitance however we already know the foward disticance so that is the problem!
            
        time = 0;
        tempGame = Instantiate(Bullet);
        killScript.bullets.Add(tempGame);
        tempGame.transform.position = shootPoint.position;
        tempGame.transform.rotation = grabPoint.rotation;
        var temprigid = tempGame.GetComponent<Rigidbody>();
        var direction = isNull? hitPoint - shootPoint.position : hitPoint;
        temprigid.linearVelocity = (direction.normalized * BulletSpeed);
        temprigid = null;
        
    }

    private void getRaycastPoint()
    {
        Ray ray = Makeray();
        Physics.Raycast(ray, out hit, 10000f);

        
    }
    


    private void GetDetails()
    {
        //Gets the Weapon script from the movement script, and then in that script get the Weapon Script data.
        data = Holding.GiveDetails().Returns();
        Damage = data.Damage;
        shootSpeed = data.fireRate;
        gunType = data.weaponType.ToString();

    }

    Ray Makeray() => Camera.main.ScreenPointToRay(new Vector2(Screen.width / 2, Screen.height / 2));

   

    
}
