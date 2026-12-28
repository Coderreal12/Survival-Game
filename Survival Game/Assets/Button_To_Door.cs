using Newtonsoft.Json.Bson;
using System.Net;
using System.Net.Sockets;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Button_To_Door : MonoBehaviour
{
    [SerializeField] private CheckPushed[] Button;
    [SerializeField] private Vector3 PushUpPerFrame;
    private bool PressThisFrame;
    private Rigidbody Rigid;

    [Header("Box Cast Variables")]
    [SerializeField] private Transform boxCastPosition;
    [SerializeField] private Vector3 HalfExtents;
    [SerializeField] private Collider[] PlayerColliders;
    [SerializeField] private LayerMask PlayerLayermask;
    private RaycastHit Hit;
    private Health PlayerHealth;
    private float time;
    [Header("Attack Variables")]
    [SerializeField] private float attackCooldown;
    [SerializeField] private float attackDamage;
    void Start()
    {
        Rigid = gameObject.GetComponent<Rigidbody>();
    }
    private void Update()
    {
        time += Time.deltaTime;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        foreach(CheckPushed Script in Button)
        {
if (Script.isPushed)
        {

                PressThisFrame = true;
                break;
        }
        else
        {

                PressThisFrame = false;
        }


        }

      
        
        Slide(PressThisFrame ? 1 : -1);
        CheckBoxForDamage(!PressThisFrame);
        
    }
    
    private void Slide(int Direction)
    {
 
        Rigid.AddForce(PushUpPerFrame.x, PushUpPerFrame.y * Direction, PushUpPerFrame.z);
    }

    private void CheckBoxForDamage(bool TurnOn)
    {
        if (TurnOn)
        {
PlayerColliders = Physics.OverlapBox(boxCastPosition.position, HalfExtents, Quaternion.identity, PlayerLayermask);
        
        if (time >= attackCooldown)
        {
foreach(Collider col in PlayerColliders)
        {
                col.GetComponent<Health>().Attack(attackDamage);
        }
            time = 0;
        }
        }
        
        
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawCube(boxCastPosition.position, HalfExtents);
    }
}
