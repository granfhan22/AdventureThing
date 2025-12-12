using UnityEngine;
using Unity.Mathematics;
using UnityEngine.UI;

public class PlayerAll : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Stat")]
    public Image[] HealthImg;
    public Sprite FullHealth;
    public Sprite EmptyHealth;
    public Text CoinTxt;
    public float CurrentHp;
    public float HP = 10;
    public float MP;
    public float Speed;
    public float EP;
    public float AtackPower = 3f;
    public float Def;
    public float CritChance;
    public float CritDame;
    public float Movement;
    public bool FacingRight;
    public Rigidbody2D RB;
    public float JumpHeight;
    public bool InGround;
    public bool Jumping;
    public Animator animator;
    public bool WallSlide;
    [Header ("Attack")]
    public Transform AttackPosition;
    public float AttackRadius = 1f;
    public LayerMask AttackLayer;
    [Header("Assets")]
    public int CurrentCoin;
    [Header("Mechanic")]
    public GameObject GameOverUI;

    protected virtual void Start()
    {
        CurrentHp = HP;
        UpdateHeart();
        FacingRight = true;
        RB = GetComponent<Rigidbody2D>();
        InGround = true;
        Jumping = false;
        WallSlide = false;
        CurrentCoin = 0;
        CoinTxt.text = "Coin: " + CurrentCoin;
    }

    public void UpdateHeart()
    {
        for(int i = 0; i< HealthImg.Length; i++)
        {
            HealthImg[i].sprite = (i < CurrentHp) ? FullHealth : EmptyHealth;   
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            CurrentCoin++;
            collision.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Collected");
            CoinTxt.text = "Coin: " + CurrentCoin;
            Destroy(collision.gameObject,1f);
        }
    }

    public void Run()
    {
        Movement = Input.GetAxis("Horizontal");
        transform.position += new Vector3(Movement, 0f, 0f) * Speed * Time.deltaTime;
        if (Movement < 0f && FacingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180, 0f);
            FacingRight = false;
        }
        else if (Movement > 0f && !FacingRight)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            FacingRight = true;
        }
        if (math.abs(Movement) > 0.1f && InGround) //chay
        {
            animator.SetFloat("Run", 1f);
        }
        else
        {
            animator.SetFloat("Run", 0f);
        }

    }
    public void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && ( InGround ||  WallSlide) )
        {
            RB.AddForce(new Vector2(0f,JumpHeight),ForceMode2D.Impulse);
            InGround = false;
            animator.SetBool("Grounded", false);
            animator.SetTrigger("Jump");
            

        }
    }
    public void Roll()
    {
        if(Input.GetKeyDown(KeyCode.Q))
        {
            animator.SetTrigger("Roll");
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            InGround = true;
            WallSlide = false;
            animator.SetBool("Grounded", true);
            animator.SetBool("WallSlide", false);
        }
        if(collision.gameObject.tag == "Wall")
        {
            animator.SetBool("WallSlide", true);
            WallSlide = true;
            InGround = false;
            animator.SetBool("Grounded", false);
        }
    }

    public void Attack()
    {
        if (Input.GetMouseButtonDown(0))//danh yeu neu nhan chuot trai
        {
            animator.SetTrigger("Attack1");
        }
        else if (Input.GetMouseButtonDown(1)) //danh manh neu an chuot phai
        {
            animator.SetTrigger("Attack2");
        }
    }
    public void Hit()
    {
       Collider2D colinfo = Physics2D.OverlapCircle(AttackPosition.position, AttackRadius, AttackLayer);
        if (colinfo)
        {
            if (colinfo.gameObject.GetComponent<Enemies>() != null)
            {
                colinfo.gameObject.GetComponent<Enemies>().GetHit(AtackPower);

            }
        }
    }
    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(AttackPosition.position, AttackRadius);
    }
    public void GetHit(float Damage)
    {
        

        CurrentHp -= Damage;
        animator.SetTrigger("Hurt");
            

    }
    public void Die()
    {
        FindFirstObjectByType<GameManager>().IsGameActive = false;
        Destroy(gameObject);
        GameOverUI.SetActive(true);
    }



}
