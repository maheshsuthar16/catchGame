using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public float gravityScale = 0.5f;
    private Rigidbody2D rb;
    public float destroyBoundary = -6f;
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
}
