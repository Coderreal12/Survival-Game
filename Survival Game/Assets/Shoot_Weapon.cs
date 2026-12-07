
using UnityEngine;

public class Shoot_Weapon : MonoBehaviour
{
    private PickUpScript Holding;
    private float shootSpeed;
    private string gunType;
    private float shootDuration;
    private WeaponScript data;
    private WeaponScript Datas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Holding = gameObject.GetComponent<PickUpScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Holding.Show() == PickUpScript.weaponState.HasItemEquiped)
        {
            GetDetails();
            Debug.Log(gunType);





        }
    }
    private void GetDetails()
    {
        //Gets the Weapon script and then in that script get the Weapon Sscript data.
        data = Holding.GiveDetails().Returns();
        
        shootDuration = data.fireRate;
        gunType = data.weaponType.ToString();
    }



}
