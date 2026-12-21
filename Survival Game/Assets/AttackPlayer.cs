
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class AttackPlayer : MonoBehaviour
{
    [Header("Boxcast Variables")]
    [SerializeField] private Transform boxCenter;
    [SerializeField] private Transform Zombiefoward;
    [SerializeField] private Vector3 halfExtents;

    private RaycastHit Hit;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.BoxCast(boxCenter.position,halfExtents,boxCenter.forward,out Hit,boxCenter.rotation,100f,LayerMask.GetMask("Player"))) Debug.Log(Hit.collider);
    }

    private void OnDrawGizmos()
    {

        Gizmos.color = Color.red;
        Gizmos.DrawCube(boxCenter.position, halfExtents);

    }


}
