using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 3;
    public int scoreValue = 10;

    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        ScoreManager.Instance.AddScore(scoreValue);

        Destroy(gameObject);
    }
}