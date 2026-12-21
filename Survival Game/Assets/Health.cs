using UnityEngine;

public class Health : MonoBehaviour
{

    private float PlayerHealth = 100f;
    
    private void Update()
    {
        Debug.Log(PlayerHealth);
    }
    public void Attack(float Deduction)
    {
        PlayerHealth -= Deduction;
    }

}
