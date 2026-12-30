using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    IInteractable current;
    void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out IInteractable found) == true)
        {
            current = found;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out IInteractable found) == true)
        {
            if(found == current)
            {
                current = null;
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
        if(Keyboard.current.eKey.wasPressedThisFrame && current != null)
        {
            current.Interact();
        }
    }
}
