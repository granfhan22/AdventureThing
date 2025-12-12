using UnityEngine;

public class SenSeiNPC1 : NPC
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject AggresiveSenSei;
    public GameObject Player;
    public GameObject VictoryUI;
    [SerializeField] private bool NPC1Done;

    protected override void Start()
    {
        base.Start();

    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
        if (manager.DialogueEnd == true)
        {
            if (NPC1Done)
            {
                GameObject AggresiveSenSeiSpawn = Instantiate(AggresiveSenSei, transform.position, Quaternion.identity);
                AggresiveSenSeiSpawn.GetComponent<Sensei>().Player = Player;
                AggresiveSenSeiSpawn.GetComponent<Sensei>().VictoryUI = VictoryUI;
                Destroy(this.gameObject);
            }
            else
            {
                Destroy(this.gameObject);
            }


        }
    }
}
