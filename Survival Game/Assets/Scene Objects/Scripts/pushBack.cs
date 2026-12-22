using UnityEngine;

public class pushBack : MonoBehaviour
{
    [Header("Sphere Cast Variables")]
    [SerializeField] private float Radius;
    [SerializeField] private Transform pushbackLocation;
    [SerializeField] private LayerMask Walls;
    [SerializeField] private float SphereCheckRadiusMultiplier; 
    [Header("Push Back variables")]
    [SerializeField] private Transform GrabPoint;
    [SerializeField] private float minumumValue;
    [SerializeField] private float maximumValue;
    private enum gunState
    {
        Touching,
        notTouching,
        nothing,
    }

    gunState playerWallState;


    float distance;

    private float FowardDis = 0;





    void Update()
    {

        


        sendSpherecast();

        switch(playerWallState)
        {
            case gunState.Touching:
                FowardDis -= 0.01f;
                break;

            case gunState.notTouching:
                FowardDis += 0.01f;
                    break;
            case gunState.nothing:

            break;
        }

        alwaysPush();

    }

    private void sendSpherecast()
    {

        playerWallState = Physics.CheckSphere(pushbackLocation.position, Radius, Walls) ? gunState.Touching : gunState.notTouching;

        //If the bigger sphere is colliding with the wall dont go back anymore
        playerWallState = Physics.CheckSphere(pushbackLocation.position, Radius * SphereCheckRadiusMultiplier, Walls) && playerWallState == gunState.notTouching? gunState.nothing : playerWallState;

    }
  

    
    private void alwaysPush()
    {
       
        FowardDis = Mathf.Clamp(FowardDis, minumumValue, maximumValue);

        
        GrabPoint.localPosition = new Vector3(GrabPoint.localPosition.x, GrabPoint.localPosition.y, FowardDis);

    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(pushbackLocation.position, Radius);
    }
}
