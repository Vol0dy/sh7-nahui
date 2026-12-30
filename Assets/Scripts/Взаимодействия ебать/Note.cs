using TMPro;
using UnityEngine;

public class Note : MonoBehaviour , IInteractable
{
    public bool noteRead;
    [TextArea]
    public string text;
    public TMP_Text tmpText;
    public GameObject panel;
    void Show()
    {
            tmpText.text = text;
            noteRead = true;
            panel.SetActive(true);
    }
    void Hide()
    {
        
            noteRead = false;
            panel.SetActive(false);
        
    }
    public void Interact()
    {
        if(noteRead == false)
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
            
            if(noteRead == true)
            {
                Hide();
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
}
