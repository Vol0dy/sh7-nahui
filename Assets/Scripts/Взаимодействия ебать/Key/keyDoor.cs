using UnityEngine;

public class keyDoor : MonoBehaviour, IInteractable
{
    public bool isPicked;

    public void Interact()
    {
        isPicked = true;
        gameObject.SetActive(false);
    }
       void Start()
    {
        
    }

     void Update()
    {
        
    }
}
