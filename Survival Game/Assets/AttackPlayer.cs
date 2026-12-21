using Unity.Mathematics;
using UnityEngine;

public class AttackPlayer : MonoBehaviour
{
    [Header("Boxcast Variables")]
    [SerializeField] private Transform boxCenter;
    [SerializeField] private Transform Zombiefoward;
    [SerializeField] private Vector3 halfExtents;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.BoxCast(boxCenter.position, halfExtents, Zombiefoward.forward, boxCenter.rotation)) Debug.Log("I Sould Be doing somethign");
    }

    private void OnDrawGizmos()
    {

        Gizmos.color = Color.red;
        Gizmos.DrawCube(boxCenter.position, halfExtents);

    }


}
