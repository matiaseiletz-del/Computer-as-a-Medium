using UnityEngine;

public class SafeArea : MonoBehaviour
{
    [SerializeField] private SpawnEnemy spawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag.Equals("Player"))
        {
            spawner.isSpawning = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag.Equals("Player"))
        {
            spawner.isSpawning = true;
        }
    }

}


