using UnityEngine;

public class controllAnimations : MonoBehaviour
{
    [SerializeField] private Animator animatorReference;
    private PickUpScript gunScript;
    private Move_Script moveScript;


    //bools & floats
    float Sprinting;
    bool Walking;
    bool Holding;

    void Start()
    {
        gunScript = gameObject.GetComponent<PickUpScript>();
        moveScript = gameObject.GetComponent<Move_Script>();


    }

    // Update is called once per frame
    void Update()
    {
        
        definebools();
        setBools();
    }

    private void setBools()
    {
        animatorReference.SetFloat("Speed", Sprinting);
        animatorReference.SetBool("Walking", Walking);
        animatorReference.SetBool("Holding", Holding);
    }


    private void definebools()
    {
Sprinting = moveScript.giveState() == Move_Script.PlayerMovementStates.sprinting ? 2 : 1;
        Walking = moveScript.giveState() == Move_Script.PlayerMovementStates.sprinting ? false : true;
        Holding = gunScript.giveState() == PickUpScript.weaponState.HasItemEquiped ? true : false;
    }
}
