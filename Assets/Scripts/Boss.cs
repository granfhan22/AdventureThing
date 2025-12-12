using UnityEngine;
using UnityEngine.SceneManagement;

public class Boss : Enemies
{
    public GameObject Victory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    public void Update()
    {
        Die();
    }

}
