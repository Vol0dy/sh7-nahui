using TMPro;
using UnityEngine;

public class Note : MonoBehaviour , IInteractable
{
    public bool isOpen;
    [TextArea]
    public string text;
    public TMP_Text tmpText;
    public GameObject panel;
    void Show()
    {
            tmpText.text = text;
            isOpen = true;
            panel.SetActive(true);
    }
    void Hide()
    {
        
            isOpen = false;
            panel.SetActive(false);
        
    }
    public void Interact()
    {
        if(isOpen == false)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
    void OnTriggerExit(Collider player)
    {
        if(player.CompareTag("Player") == true)
        {
            
            if(isOpen == true)
            {
                Hide();
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
}
