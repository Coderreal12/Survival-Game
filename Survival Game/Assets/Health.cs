using UnityEngine;

public class Health : MonoBehaviour
{

    private float PlayerHealth = 100f;
    
    private void Update()
    {
       
    }
    public void Attack(float Deduction)
    {
        PlayerHealth -= Deduction;
    }

    public float ShowHealth() => PlayerHealth;
}
