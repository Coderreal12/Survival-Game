using System.Runtime.CompilerServices;
using UnityEngine;

public class CheckPushed : MonoBehaviour
{
    [SerializeField] private Transform Raycast;
    [SerializeField] private float RaycastMaxdistance;
    [SerializeField] private Enemy_Controller[] Zombies;
    public bool isPushed { get; private set; }

    private void Update()
    {
        Debug.DrawRay(Raycast.position, Vector3.down);
        isPushed = Physics.Raycast(Raycast.position, Vector3.down, RaycastMaxdistance, LayerMask.GetMask("Ground"));
     
    }

    



}
