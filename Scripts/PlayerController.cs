using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 5f;
    public float sideSpeed = 7f;

    [Header("Pathway Limits")]
    public float minX = -3.5f;
    public float maxX = 3.5f;

    private GameManager gameManager;

   
    private float lastHitTime = -10f;
    public float hitCooldown = 0.5f;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogError("GameManager was not found!");
        }
    }

    private void Update()
    {
        MoveForward();
        MoveSideways();
        LimitPlayerPosition();
    }

    private void MoveForward()
    {
        transform.Translate(
            Vector3.forward * forwardSpeed * Time.deltaTime
        );
    }

    private void MoveSideways()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        transform.Translate(
            Vector3.right * horizontalInput * sideSpeed * Time.deltaTime
        );
    }

    private void LimitPlayerPosition()
    {
        Vector3 position = transform.position;

        position.x = Mathf.Clamp(
            position.x,
            minX,
            maxX
        );

        transform.position = position;
    }

    

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("COLLISION WITH: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            HitObstacle(collision.gameObject);
        }
    }

   

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER WITH: " + other.gameObject.name);

        if (other.CompareTag("Obstacle"))
        {
            HitObstacle(other.gameObject);
        }
    }

    
    private void HitObstacle(GameObject obstacle)
    {
        
        if (Time.time - lastHitTime < hitCooldown)
        {
            return;
        }

        lastHitTime = Time.time;

        Debug.Log(" OBSTACLE HIT!");

        if (gameManager != null)
        {
            gameManager.PlayerHit();
        }
        else
        {
            Debug.LogError("GameManager reference is NULL!");
        }

        
        Destroy(obstacle);
    }
}