using UnityEngine;

public class Health : MonoBehaviour
{

    private float PlayerHealth = 100f;
    private Die_Player PlayerDie;
   
    private void Start()
    {
        PlayerDie = gameObject.GetComponent<Die_Player>();
    }
    private void Update()
    {
        if (PlayerHealth <= 0) Die();
        PlayerHealth = Mathf.Clamp(PlayerHealth, 0, 100);
        

    }
    public void Attack(float Deduction)
    {
        PlayerHealth -= Deduction;
    }
    private void Die()
    {
        PlayerDie.enabled = true;
    }

    public float ShowHealth() => PlayerHealth;
}
