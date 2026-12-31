using UnityEngine;


public class DoorInteract : MonoBehaviour, IInteractable
{
    public Transform doorZone;
    public keyDoor requiredkey;
    
    public bool open;
    void Open()
    {
        doorZone.Rotate(0f,90f,0f);
        open = true;
    }
    public void Interact()
    {
        if(requiredkey != null && requiredkey.isPicked == false)
        {
            Debug.Log("Заперто");
            return;
        }
        else 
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
    void Close()
    {
        doorZone.Rotate(0f,-90f,0f);
        open = false;
    }
   
    void OnTriggerExit(Collider player)
    {
        if(player.CompareTag("Player") == true)
        {
            
            if(open == true)
            {
                Close();
            }
        }
    }
}
