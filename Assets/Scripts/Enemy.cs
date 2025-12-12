using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float HP ;
    public float def ;
    public float speed = 2.5f;
    public float AttackPower = 2;
    public float ChaseRange = 5f;
    public float AttackRange = 3f;
    [Header("Mechanic")]
    public bool facingright;
    public GameObject Player;
    public LayerMask Ground;
    public Transform DetectPoint;
    public float Distance = 1f;
    public Animator Animator;
    public float DistanceFromPlayer;
    public Rigidbody2D rb;
    [Header("Attack")] 
    public Transform AttackPosition;
    public float AttackRadius = 1f;
    public LayerMask AttackLayer;
    [Header("Drop")]
    public GameObject Coin;
    public GameObject Gem;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        facingright = true;
        rb = GetComponent<Rigidbody2D>();
        Player = GameObject.FindGameObjectWithTag("Player");
        


    }

    // Update is called once per frame
     void Update()
    {
        if (HP <= 0)
        {
            Die();
        }
        if (FindFirstObjectByType<GameManager>().IsGameActive == false)
        {
            return;
        }
        else
        {
            DistanceFromPlayer = Vector2.Distance(transform.position, Player.transform.position);
            if (Vector2.Distance(transform.position, Player.transform.position) <= ChaseRange)
            {
                if (transform.position.x > Player.transform.position.x && facingright)
                {
                    Flip(false); // Lật sang trái nếu Char1 ở bên trái
                }
                else if (transform.position.x < Player.transform.position.x && !facingright)
                {
                    Flip(true); // Lật sang phải nếu Char1 ở bên phải
                }
                if (Vector2.Distance(transform.position, Player.transform.position) > AttackRange)
                {
                    Vector2 Target = new Vector2(Player.transform.position.x, rb.position.y);
                    rb.MovePosition(Vector2.MoveTowards(transform.position, Target, speed * Time.deltaTime));
                    Animator.SetFloat("Run", 1);
                    Animator.SetBool("Attack", false);
                }
                else
                {
                    Animator.SetFloat("Run", 0);
                    Animator.SetBool("Attack", true);
                }
            }
            else
            {
                transform.Translate(Vector2.left * Time.deltaTime * speed);

                RaycastHit2D hit = Physics2D.Raycast(DetectPoint.position, Vector2.down, Distance, Ground);

                if (!hit)
                {
                    if (facingright)
                    {
                        transform.eulerAngles = new Vector3(0, -180, 0);
                        facingright = false;
                    }
                    else
                    {
                        transform.eulerAngles = new Vector3(0f, 0, 0f);
                        facingright = true;
                    }
                }

            }
        }
    }
    public void Attack()
    {
       Collider2D colinfo =  Physics2D.OverlapCircle(AttackPosition.position, AttackRadius, AttackLayer);
        if(colinfo)
        {
            if (colinfo.gameObject.GetComponent<Char1>() != null)
            {
                colinfo.gameObject.GetComponent<Char1>().GetHit(AttackPower);

            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if(DetectPoint == null)
        {
            return;
        }    
        Gizmos.color = Color.green;
        Gizmos.DrawRay(DetectPoint.position, Vector2.down * Distance);
        Gizmos.color= Color.red;
        if(AttackPosition == null)
        {
            return;
        }
        Gizmos.DrawWireSphere(AttackPosition.position, AttackRadius);
        
        
    }
    public void GetHit(float Damage)
    {
        

        HP -= (Damage);
            Animator.SetTrigger("Hurt");
        
    }
    public void Die()
    {
        DropCoin();
            Destroy(gameObject);
        
    }
    void Flip(bool faceRight)
    {
        if (faceRight)
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
        else
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
        facingright = faceRight;
    }
    public void DropCoin()
    {
        Instantiate(Coin,transform.position, Quaternion.identity);
    }
}
