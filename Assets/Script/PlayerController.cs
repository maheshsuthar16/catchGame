using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float boundary = 7f;
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float movementX = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * movementX * speed * Time.deltaTime);
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -boundary , boundary);
        transform.position = position;

        
    
    }
}
