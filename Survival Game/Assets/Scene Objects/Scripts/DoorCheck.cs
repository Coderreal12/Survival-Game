using UnityEngine;

public class DoorCheck : MonoBehaviour
{
    private enum LockStatus
    {
        Locked,
        Open,

    }

    [SerializeField] private LockStatus lockStatus;


    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {

        }
    }

    private void Update()
    {
        
    }
}
