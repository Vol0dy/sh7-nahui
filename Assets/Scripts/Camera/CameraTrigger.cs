using UnityEngine;

public class CameraTrigger : MonoBehaviour
{
    public Camera cameraEnabled;
    private static Camera current;
    // public Camera cameraDisabled;
     void OnTriggerEnter(Collider player)
    {
        
        if(player.CompareTag("Player") == true)
        {
            
            if(current != null)
            {
                current.enabled = false;
            }
            // cameraDisabled.enabled = false;
            cameraEnabled.enabled = true;

            current = cameraEnabled;
            // volume.weight = 1;
            // cam.clearFlags = CameraClearFlags.SolidColor;
            // cam.backgroundColor = underwaterColor;
            // RenderSettings.fog = true;
            // RenderSettings.fogColor = underwaterColor;
            
            
        } 
    }   
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
}



