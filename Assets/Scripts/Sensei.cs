using UnityEngine;

public class Sensei : Enemies
{
    public GameObject VictoryUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        
       base.Start();
        
    }

    // Update is called once per frame
    public void Update()
    {
        EnemyLogic();
        OnDie();
    }
    public void OnDie()
    {
        if(HP <= 0)
        {
            VictoryUI.SetActive(true);
            Destroy(gameObject);
            Time.timeScale = 0;

        }
    }

}
