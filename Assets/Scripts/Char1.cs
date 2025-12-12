
using Unity.Mathematics;
using UnityEngine;

public class Char1 : PlayerAll
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        if(CurrentHp <= 0)
        {
            Die();
        }
        UpdateHeart();
        Jump();
        Run();
        Attack();
        animator.SetFloat("AirSpeedY", RB.linearVelocity.y);
        Roll();
        
        if(HP <= 0)
        {
            Die();
        }

    }
}

    