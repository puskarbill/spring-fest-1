using UnityEngine;

public class MissileController : MonoBehaviour
{
    public float missileSpeed = 25f;

    void Update()
    {
        transform.Translate(Vector3.up * missileSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            // Explosion effect
            if (GameManager.Instance != null && GameManager.Instance.explosion != null)
            {
                GameObject explosionEffect = Instantiate(
                    GameManager.Instance.explosion,
                    transform.position,
                    transform.rotation
                );
                Destroy(explosionEffect, 2f);
            }

            // Track kill in LevelManager
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.AddKill();
            }

            Destroy(this.gameObject);
            Destroy(collision.gameObject);
        }
    }
}