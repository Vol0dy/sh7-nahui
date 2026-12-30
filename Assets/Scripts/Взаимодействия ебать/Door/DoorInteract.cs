using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteract : MonoBehaviour
{
    public Transform doorZone;
    public bool playerIsHere;
    public bool open;
    void Open()
    {
        doorZone.Rotate(0f,90f,0f);
        open = true;
    }
    void Close()
    {
        doorZone.Rotate(0f,-90f,0f);
        open = false;
    }
     void OnTriggerEnter(Collider player)
    {
        Debug.Log(player.name);
        if(player.CompareTag("Player") == true)
        {
            
            playerIsHere = true;
            
            
        } 
    }
    void OnTriggerExit(Collider player)
    {
        if(player.CompareTag("Player") == true)
        {
            playerIsHere = false;
            if(open == true)
            {
                doorZone.Rotate(0f,-90f,0f);
                open = false;

            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if(playerIsHere && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!open)
            {
                Open();
            }
            else
            {
                Close();
            }
        }
    }
}
