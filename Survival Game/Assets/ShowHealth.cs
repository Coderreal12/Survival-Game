using UnityEngine;
using TMPro;
public class ShowHealth : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField] private Health HealthScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Text.SetText("Health:" + HealthScript.ShowHealth());
    }
}
