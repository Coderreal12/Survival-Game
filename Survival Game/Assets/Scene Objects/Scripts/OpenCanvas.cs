using UnityEngine;

public class OpenCanvas : MonoBehaviour
{
    [SerializeField] private GameObject newCanvas;
    [SerializeField] private GameObject AttatchedCanvas;

    
    private void Update()
    {

        
    }

    public void Open()
    {
        AttatchedCanvas.SetActive(!AttatchedCanvas.activeSelf);
        
        newCanvas.SetActive(!newCanvas.activeSelf);
    }
}
