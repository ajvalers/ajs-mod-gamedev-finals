using UnityEngine;

public class Wisp : MonoBehaviour
{

    [SerializeField] private float floatAmplitude = 0.1f;
    [SerializeField] private float floatSpeed = 2f;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }
    void Update()
    {
    
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        FindObjectOfType<Health>().AddScore();
        Destroy(gameObject);
    }
}
