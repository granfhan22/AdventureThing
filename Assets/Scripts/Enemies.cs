using UnityEngine;

public class Enemies : MonoBehaviour
{
    [Header("Stats")]
    public float HP = 10f;
    public float def = 0f;
    public float speed = 2.5f;
    public float AttackPower = 2f;
    public float ChaseRange = 5f;
    public float AttackRange = 1.5f;

    [Header("Mechanic")]
    public GameObject Player;
    public LayerMask Ground;
    public Transform DetectPointHead;
    public Transform DetectPointTail;
    public float Distance = 1f;
    public Animator animator;
    public Rigidbody2D rb;

    private float DistanceFromPlayer;
    private float LastTimeAttack;
    public float AttackCooldown = 2f;

    [Header("Attack")]
    public Transform AttackPosition;
    public float AttackRadius = 1f;
    public LayerMask AttackLayer;

    [Header("Drop")]
    public GameObject Coin;
    public GameObject Gem;

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Player = GameObject.FindGameObjectWithTag("Player");
    }
    private void Update()
    {
        EnemyLogic();
    }

    public void EnemyLogic()
    {
        if (FindFirstObjectByType<GameManager>().IsGameActive == false || Player == null) return;

        DistanceFromPlayer = Vector2.Distance(transform.position, Player.transform.position);

        if (DistanceFromPlayer <= ChaseRange)
        {
            if (!IsFacingPlayer()) Flip();

            if (DistanceFromPlayer > AttackRange)
            {
                ChasePlayer();
            }
            else
            {
                TryAttack();
            }
        }
        else
        {
            Patrol();
        }
    }


    public void ChasePlayer()
    {
        Vector2 target = new Vector2(Player.transform.position.x, rb.position.y);
        rb.MovePosition(Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime));
        animator.SetFloat("Speed", speed); // chạy
    }

    public void Patrol()
    {
        Vector2 target = new Vector2(DetectPointHead.position.x, rb.position.y);
        rb.MovePosition(Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime));
        animator.SetFloat("Speed", speed);

        RaycastHit2D hit = Physics2D.Raycast(DetectPointHead.position, Vector2.down, Distance, Ground);
        if (!hit) Flip();
    }
    public void TryAttack()
    {
        animator.SetFloat("Speed", 0); // dừng lại
        if (Time.time >= LastTimeAttack + AttackCooldown)
        {
            animator.SetTrigger("Attack");
            LastTimeAttack = Time.time;
        }
    }

    public void Attack()
    {
        Collider2D hit = Physics2D.OverlapCircle(AttackPosition.position, AttackRadius, AttackLayer);
        if (hit && hit.GetComponent<Char1>() != null)
        {
            hit.GetComponent<Char1>().GetHit(AttackPower);
        }
    }

    public void GetHit(float damage)
    {
        HP -= damage;
        animator.SetTrigger("Hurt");

        if (HP <= 0) Die();
    }

    public void Die()
    {
        animator.SetBool("Death", true);
        DropCoin();
        Destroy(gameObject, 1f);
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public bool IsFacingPlayer()
    {
        return Vector2.Distance(DetectPointHead.position, Player.transform.position) <
               Vector2.Distance(DetectPointTail.position, Player.transform.position);
    }

    public void DropCoin()
    {
        Instantiate(Coin, transform.position, Quaternion.identity);
    }

    private void OnDrawGizmosSelected()
    {
        if (DetectPointHead != null)
            Gizmos.DrawRay(DetectPointHead.position, Vector2.down * Distance);

        if (DetectPointTail != null)
            Gizmos.DrawRay(DetectPointTail.position, Vector2.down * Distance);

        if (AttackPosition != null)
            Gizmos.DrawWireSphere(AttackPosition.position, AttackRadius);
    }
}
