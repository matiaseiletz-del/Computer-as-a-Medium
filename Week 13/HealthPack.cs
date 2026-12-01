using UnityEngine;

public class HealthPack : MonoBehaviour
{
    [SerializeField] private Vector2 spawnBounds;

    public PlayerHealth playerHealth;
    private void Awake()
    {
        SetSpawn();
    }

    private void SetSpawn()
    {
        transform.position = new Vector2(
            Random.Range(-spawnBounds.x, spawnBounds.x),
            Random.Range(-spawnBounds.y, spawnBounds.y)
        );
    }

    public void SetSpawnBounds(Vector2 bounds)
    {
        spawnBounds = bounds;

    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth.AddHealth(30);
            Destroy(gameObject);
        }
    }
}
