using TMPro;
using UnityEngine;

public class Die_Player : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] Scripts;
    [SerializeField] private Animator PlayerAnimator;
    [SerializeField] private Rigidbody[] AllRigidBodies;
    [SerializeField] private Transform Camera;
    const int Head = 9;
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


        Camera.SetParent(AllRigidBodies[Head].transform);
        Camera.LookAt(AllRigidBodies[Head].transform);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
