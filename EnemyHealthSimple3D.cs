using UnityEngine;

public class EnemyHealthSimple3D : MonoBehaviour
{
    public float startingHealth = 50f;
    private float currentHealth;

    void Start()
    {
        currentHealth = startingHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);

        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 1)
        {
            if (GameManager3D.Instance != null)
            {
                GameManager3D.Instance.Win();
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}