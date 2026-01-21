using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public GameObject missile;
    public Transform missileSpawnPosition;
    public float destroyTime = 5f;
    public Transform muzzleSpawnPosition;

    private Rigidbody2D rb;
    private Camera mainCam;

    // Screen bounds
    private float minX, maxX, minY, maxY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        mainCam = Camera.main;
        CalculateBounds();
    }

    void FixedUpdate()
    {
        PlayerMovement();
        ClampPosition();
    }

    void Update()
    {
        PlayerShoot();
    }

    // ---------------- MOVEMENT ----------------

    void PlayerMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        rb.velocity = new Vector2(x, y) * speed;
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }

    // ---------------- SHOOT ----------------

    void PlayerShoot()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnMissile();
            SpawnMuzzleFlash();
        }
    }

    void SpawnMissile()
    {
        GameObject m = Instantiate(
            missile,
            missileSpawnPosition.position,
            missileSpawnPosition.rotation
        );

        Destroy(m, destroyTime);
    }

    void SpawnMuzzleFlash()
    {
        if (GameManager.Instance != null && GameManager.Instance.muzzleFlash != null)
        {
            GameObject muzzle = Instantiate(
                GameManager.Instance.muzzleFlash,
                muzzleSpawnPosition.position,
                muzzleSpawnPosition.rotation
            );

            Destroy(muzzle, destroyTime);
        }
    }

    // ---------------- COLLISION ----------------

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (GameManager.Instance != null && GameManager.Instance.explosion != null)
            {
                GameObject explosion = Instantiate(
                    GameManager.Instance.explosion,
                    transform.position,
                    Quaternion.identity
                );
                Destroy(explosion, 2f);
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);

            if (LevelManager.Instance != null)
                LevelManager.Instance.PlayerDied();
        }
    }

    // ---------------- BOUNDS CALC ----------------

    void CalculateBounds()
    {
        float camHeight = 2f * mainCam.orthographicSize;
        float camWidth = camHeight * mainCam.aspect;

        float padding = 0.5f; // player half-width safety

        minX = -camWidth / 2f + padding;
        maxX = camWidth / 2f - padding;
        minY = -camHeight / 2f + padding;
        maxY = camHeight / 2f - padding;
    }
}
