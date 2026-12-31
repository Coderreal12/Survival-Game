using UnityEngine;
using UnityEngine.InputSystem;

public class OpenCabinets : MonoBehaviour
{
    //Non-Serializable Fields
    private RaycastHit Hit;
    [Header("Raycast Variables")]
    [SerializeField] private float RaycastDistance;
    [SerializeField] private LayerMask Layermasks;
    [SerializeField] private InputActionReference Interact;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (DetectsOpenableItem() && Interact.action.WasPressedThisFrame())
        {
            Open();
        }
        
    }
    private bool DetectsOpenableItem()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        
            return Physics.Raycast(ray,out Hit, RaycastDistance, Layermasks);
        
           
    }
    private void Open()
    {
        Hit.collider.GetComponent<Open>().SwitchBool();
    }

}
