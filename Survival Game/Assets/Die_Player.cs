using TMPro;
using UnityEngine;

public class Die_Player : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] Scripts;
    [SerializeField] private Animator PlayerAnimator;
    [SerializeField] private Rigidbody[] AllRigidBodies;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        


        foreach(MonoBehaviour Script in Scripts)
        {
            Script.enabled = false;
        }

        foreach(Rigidbody Rigid in AllRigidBodies)
        {
            Rigid.isKinematic = false;
        }

        PlayerAnimator.enabled = false;



    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
