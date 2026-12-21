using UnityEngine;
using UnityEngine.Animations.Rigging;

public class controllAnimations : MonoBehaviour
{
    [SerializeField] private Animator animatorReference;
    [SerializeField] private TwoBoneIKConstraint inverseKinematic;
    private PickUpScript gunScript;
    private Move_Script moveScript;


    //bools & floats
    float Sprinting;
    bool Walking;
    bool Holding;
    bool falling;
    float inverseWeight;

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
        animatorReference.SetBool("Falling", falling);
        inverseKinematic.weight = inverseWeight;
    }


    private void definebools()
    {
        Sprinting = moveScript.giveState() == Move_Script.PlayerMovementStates.sprinting ? 2 : 1;
        Walking = moveScript.giveState() == Move_Script.PlayerMovementStates.Walking || moveScript.giveState() == Move_Script.PlayerMovementStates.sprinting ? true : false;
        Holding = gunScript.giveState() == PickUpScript.weaponState.HasItemEquiped ? true : false;
        falling = moveScript.giveState() == Move_Script.PlayerMovementStates.Falling ? true : false;
        inverseWeight = gunScript.giveState() == PickUpScript.weaponState.HasItemEquiped ? 1 : 0; 
    }
}
