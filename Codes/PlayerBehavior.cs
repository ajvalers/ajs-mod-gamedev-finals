using System.Collections;
using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float jumpSpeed = 7f;

    [SerializeField] float climbSpeed = 5f;
    [SerializeField] float atkRange = 5f;
    [SerializeField] Vector2 hitKick = new Vector2(50f, 50f);
    [SerializeField] AudioClip jumpSFX, attackSFX, walkSFX, ouchSFX;
    [SerializeField] Transform range;
    [SerializeField] private Animator hand1Animator;
    [SerializeField] private Animator hand2Animator;
    [SerializeField] private Animator hand3Animator;
    [SerializeField] private Animator hand4Animator;
    [SerializeField] private Animator hand5Animator;
    [SerializeField] private Animator hand6Animator;
    [SerializeField] private Animator hand7Animator;
    [SerializeField] private Animator hand8Animator;

    public Rigidbody2D playerBody;
    public AudioSource playerAudio;
    public Animator playerAnimator;
    public BoxCollider2D playerCollider;
    public Transform spawnPoint;
    public Transform teleportPoint;
    bool isHurting = false;


    void Start()
    {
        playerAnimator = GetComponent<Animator>();
        playerCollider = GetComponent<BoxCollider2D>();
        playerAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!isHurting)
        {
            Run();
            Jump();
            Climb();
            Attack();
            Respawn();
            if (playerCollider.IsTouchingLayers(LayerMask.GetMask("enemy")))
            { PlayerHit(); }
            ExitLevel();
        }
    }

    private void Run()
    {
        float controlRun = Input.GetAxis("Horizontal");

        Vector2 playerVelocity = new Vector2(controlRun * runSpeed, playerBody.linearVelocity.y);
        playerBody.linearVelocity = playerVelocity;

        FlipSprite();
        bool runningLR = Mathf.Abs(playerBody.linearVelocity.x) > Mathf.Epsilon;
        playerAnimator.SetBool("running", runningLR);
    }

    private void Jump()
    {
        if (!playerCollider.IsTouchingLayers(LayerMask.GetMask("ground")))
        { return; }

        bool jumpingUD = Input.GetButtonDown("Jump");

        if (jumpingUD)
        {
            Vector2 jumpVelocity = new Vector2(playerBody.linearVelocity.x, jumpSpeed);
            playerBody.linearVelocity = jumpVelocity;
            playerAudio.PlayOneShot(jumpSFX);
        }
    }

    private void Climb()
    {
        if (playerCollider.IsTouchingLayers(LayerMask.GetMask("climbables")))
        {
            playerBody.gravityScale = 0f;
            float controlClimb = Input.GetAxis("Vertical");
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, controlClimb * climbSpeed);
            playerAnimator.SetBool("climbing", Mathf.Abs(controlClimb) > 0.01f);
        }
        else
        {
            playerBody.gravityScale = 1f;
            playerAnimator.SetBool("climbing", false);
        }
    }

    private void Attack()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            playerAnimator.SetTrigger("attack");
            playerAudio.PlayOneShot(attackSFX);

            Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(range.position, atkRange, LayerMask.GetMask("enemy"));

            foreach (Collider2D enemy in enemiesHit)
            {
                EnemyBehavior eb = enemy.GetComponent<EnemyBehavior>();
                if (eb != null)
                {
                    FindObjectOfType<Health>().AddScore();
                    FindObjectOfType<Health>().AddScore();
                    eb.Explode(); 
                }
            }
        }
    }

    private void PlayerHit()
    {
        playerBody.linearVelocity = hitKick * new Vector2(-transform.localScale.x, 1f);
        playerAnimator.SetTrigger("hit");
        playerAudio.PlayOneShot(ouchSFX);
        FindObjectOfType<Health>().ProcessPlayerDeath();
        StartCoroutine(StopHurting());
    }

    IEnumerator StopHurting()
    {
        yield return new WaitForSeconds(5f);
        isHurting = false;
    }

    private float stepTimer = 0f;
private float stepInterval = 0.3f; 

private void FlipSprite()
{
    bool runningLR = Mathf.Abs(playerBody.linearVelocity.x) > Mathf.Epsilon;

    if (runningLR)
    {
        transform.localScale = new Vector2(Mathf.Sign(playerBody.linearVelocity.x), 1f);

        if (playerCollider.IsTouchingLayers(LayerMask.GetMask("ground")))
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                playerAudio.PlayOneShot(walkSFX);
                stepTimer = stepInterval;
            }
        }
        else
        {
           
            stepTimer = 0f;
        }
    }
    else
    {
        stepTimer = 0f;
    }
}


    private void Respawn()
    {
        if (playerCollider.IsTouchingLayers(LayerMask.GetMask("obstacles")))
        {
            playerAnimator.SetTrigger("hit");
            playerAudio.PlayOneShot(ouchSFX);
            playerBody.linearVelocity = hitKick * new Vector2(-transform.localScale.x, 1f);
            FindObjectOfType<Health>().ProcessPlayerDeath();
            StartCoroutine(StopHurting());
        }
    }

    private void ExitLevel()
    {
        
        if (!playerCollider.IsTouchingLayers (LayerMask.GetMask ("portal"))) { return; }
        if(Input.GetButtonDown("Vertical"))
        {

        FindObjectOfType<Portal>().StartLoadingNextLevel();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("trigger1"))
        {
            hand1Animator.SetTrigger("trigger");
        }

        if (other.CompareTag("trigger2"))
        {
            hand2Animator.SetTrigger("trigger");
        }

        if (other.CompareTag("trigger3"))
        {
            hand3Animator.SetTrigger("trigger");
        }

        if (other.CompareTag("trigger4"))
        {
            hand4Animator.SetTrigger("trigger");
        }

        if (other.CompareTag("trigger5"))
        {
            hand5Animator.SetTrigger("trigger");
        }

        if (other.CompareTag("trigger6"))
        {
            hand6Animator.SetTrigger("trigger");
        }

        if (other.CompareTag("trigger7"))
        {
            hand7Animator.SetTrigger("trigger");
        }

        if (other.CompareTag("trigger8"))
        {
            hand8Animator.SetTrigger("trigger");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(range.position, atkRange);
    }

}