using UnityEngine;

public class PlayerController : MonoBehaviour {
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gridSize = 0.5f;
    private Vector2 direction = Vector2.right;
    private Vector2 nextDirection = Vector2.right;
    private Rigidbody2D rb;
    private float moveTimer = 0f;
    private GameManager gameManager;
    private Animator animator;

    private void Start() {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
        animator = GetComponent<Animator>();
    }

    private void Update() {
        HandleInput();
    }

    private void FixedUpdate() {
        MovePlayer();
    }

    private void HandleInput() {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            nextDirection = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            nextDirection = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            nextDirection = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            nextDirection = Vector2.right;
    }

    private void MovePlayer() {
        moveTimer += Time.fixedDeltaTime;
        if (moveTimer >= 1f / moveSpeed) {
            if (CanMoveTo(transform.position + (Vector3)nextDirection * gridSize)) {
                direction = nextDirection;
            }
            if (CanMoveTo(transform.position + (Vector3)direction * gridSize)) {
                transform.position += (Vector3)direction * gridSize;
            }
            moveTimer = 0f;
        }
    }

    private bool CanMoveTo(Vector3 targetPosition) {
        Collider2D hit = Physics2D.OverlapBox(targetPosition, Vector2.one * (gridSize * 0.8f), 0f, LayerMask.GetMask("Wall"));
        return hit == null;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Fish")) {
            gameManager.AddScore(10);
            Destroy(collision.gameObject);
        } else if (collision.CompareTag("Enemy")) {
            gameManager.LoseLife();
        }
    }
}