using UnityEngine;

public class LightController : MonoBehaviour
{
    public Light targetLight; 
    public bool isOn = true;  
    public GameObject hintText; 

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.F) && hintText.activeSelf)
        {
            ToggleLight();
        }
    }

    public void ToggleLight()
    {
        isOn = !isOn;
        targetLight.enabled = isOn;
    }
}