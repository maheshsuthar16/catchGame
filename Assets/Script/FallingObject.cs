using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public float gravityScale = 0.5f;
    private Rigidbody2D rb;
    public float destroyBoundary = -6f;
    private bool isCaught = false;
    public int point = 10;
    void Awake()
    {
        rb= GetComponent<Rigidbody2D>();

    }
    void Start()
    {
      
        rb.gravityScale = gravityScale;         
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y  < destroyBoundary)
        {
            Destroy(gameObject);
            
        }
        
    }
    void OnTriggerEnter2D(Collider2D other)

    {
        Debug.Log("Collided with: " + other.name);
        Debug.Log("Collided with tag: " + other.tag);
        if (other.CompareTag("Player"))
        {
            isCaught = true;
            GameManager.Instance.AddScore(point);
            Destroy(gameObject);
        }
    }
}
