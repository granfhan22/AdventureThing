using TMPro;
using UnityEngine;

public class dialogueManager : MonoBehaviour
{
    public TextMeshPro DialogueText;
    public bool isDialogueActive = false;
    public string[] Dialogue;
    public int CurrentDialogue ;
    public bool DialogueEnd = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DialogueText.gameObject.SetActive(false);
        
    }

    public void ActiveDialogue()
    {
        isDialogueActive=true;
        DialogueText.gameObject.SetActive(true);
        
        UpdateDialogue();
    }

    public void UpdateDialogue()
    {
        DialogueText.text = Dialogue[CurrentDialogue];
    }
    public void NextDialogue()
    {
        CurrentDialogue++;
        if(CurrentDialogue < Dialogue.Length)
        {
            UpdateDialogue();
        }
        else
        {
            EndDialogue();
            CurrentDialogue = 0;
        }
    }
    public void EndDialogue()
    {
        DialogueText.gameObject.SetActive(false);
        
        isDialogueActive = false ;
        DialogueEnd = true;
        

    }
    // Update is called once per frame
    void Update()
    {
        if (isDialogueActive && Input.GetKeyDown(KeyCode.E)) 
        {
            NextDialogue(); 
        }
    }
}
