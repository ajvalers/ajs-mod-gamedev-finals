using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private Animator gibbyAnimator;
    public AudioSource gibbyAudio;
    [SerializeField] private float floatAmplitude = 0.1f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] AudioClip dieSFX;

    private Vector3 startPos;
    private bool isAlert = false;
    private bool isDead = false;

    void Start()
    {
        gibbyAnimator = GetComponent<Animator>();
        gibbyAudio = GetComponent<AudioSource>();
        startPos = transform.position;
    }

    void Update()
    {
        if (!isAlert && !isDead)
        {
            float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
            transform.position = new Vector3(startPos.x, newY, startPos.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.CompareTag("Player"))
        {
            gibbyAnimator.SetTrigger("alert");
            gibbyAudio.PlayOneShot(dieSFX);
            isAlert = true;
        }
    }

    public void Explode()
    {
        if (isDead) return;
        isDead = true;
        gibbyAnimator.SetTrigger("alert");
        gibbyAudio.PlayOneShot(dieSFX);
    }

    private void Boom()
    {
        Destroy(gameObject);
    }
}
