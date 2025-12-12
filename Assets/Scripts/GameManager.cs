using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool IsGameActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsGameActive = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsGameActive)
        {
            Debug.Log("Game Over");
        }

    }
}
