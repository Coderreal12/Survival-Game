using UnityEngine;

public class Timescale : MonoBehaviour
{
    [SerializeField] GameObject self;
    bool on;
    
    private void Update()
    {
        on = self.activeSelf;
        Time.timeScale = on? 1 : 0;
        
    }

}
