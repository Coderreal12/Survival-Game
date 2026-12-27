using UnityEngine;

public class CheckPushed : MonoBehaviour
{
    [SerializeField] private Transform Raycast;
    [SerializeField] private float RaycastMaxdistance;
    public bool isPushed { get; private set; }

    private void Update()
    {
        
        isPushed = Physics.Raycast(Raycast.position, Vector3.down, RaycastMaxdistance, LayerMask.GetMask("Ground"));
        
    }




}
