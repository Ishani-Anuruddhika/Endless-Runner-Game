using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private bool scoreAdded = false;

    private GameManager gameManager;
    private Transform player;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        transform.Translate(
            Vector3.back * moveSpeed * Time.deltaTime
        );

        CheckForSuccessfulDodge();
    }

    private void CheckForSuccessfulDodge()
    {
        if (scoreAdded || player == null || gameManager == null)
            return;

        if (transform.position.z < player.position.z)
        {
            scoreAdded = true;

            gameManager.AddScore();
        }
    }
}