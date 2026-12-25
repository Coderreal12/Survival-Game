using UnityEngine;
using UnityEngine.Animations.Rigging;

public class controllAnimations : MonoBehaviour
{
    [SerializeField] private Animator animatorReference;
    [SerializeField] private TwoBoneIKConstraint inverseKinematic;
    private PickUpScript gunScript;
    private Move_Script moveScript;


    //bools & floats
    bool Sprinting;
    bool Walking;
    bool Holding;
    bool falling;
    float inverseWeight;
    bool Sliding;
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
        animatorReference.SetBool("Sprinting", Sprinting);
        animatorReference.SetBool("Walking", Walking);
        animatorReference.SetBool("Holding", Holding);
        animatorReference.SetBool("Falling", falling);
        animatorReference.SetBool("Sliding", Sliding);
        inverseKinematic.weight = inverseWeight;
    }


    private void definebools()
    {
        Sprinting = moveScript.giveState() == Move_Script.PlayerMovementStates.sprinting;
        Walking = moveScript.giveState() == Move_Script.PlayerMovementStates.Walking;
        Holding = gunScript.giveState() == PickUpScript.weaponState.HasItemEquiped;
        falling = moveScript.giveState() == Move_Script.PlayerMovementStates.Falling;
        inverseWeight = gunScript.giveState() == PickUpScript.weaponState.HasItemEquiped ? 1 : 0;
        Sliding = moveScript.giveState() == Move_Script.PlayerMovementStates.Sliding;
    }

    


}
