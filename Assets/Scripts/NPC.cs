using Unity.VisualScripting;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public dialogueManager manager;
    public bool IsNearPlayer = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if(IsNearPlayer && Input.GetKeyDown(KeyCode.E))
        {
            manager.ActiveDialogue();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            IsNearPlayer = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            IsNearPlayer = false;
        }
    }
}
