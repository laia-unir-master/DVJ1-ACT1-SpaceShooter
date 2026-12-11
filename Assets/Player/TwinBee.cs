using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float screenPadding = 0.5f;

    [Space]
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;
    [SerializeField] private float tripleShotAngle = 15f;

    [Space]
    [Header("Bomb")]
    [SerializeField] private int maxBombs = 3;

    [Space]
    [Header("Animation")]
    [SerializeField] private Animator animator;

    [Space]
    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    Vector2 rawMovement;
    bool mustShoot = false;
    int currentBombs;
    bool hasTripleShot = false;
    Coroutine tripleShotCoroutine;

    Vector2 minBounds;
    Vector2 maxBounds;

    void Start()
    {
        Camera mainCamera = Camera.main;
        minBounds = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        maxBounds = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        currentBombs = maxBombs;
        GameManager.Instance.UpdateBombs(currentBombs);
    }

    void Update()
    {
        Vector3 newPosition = transform.position + (Vector3)(rawMovement * speed) * Time.deltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, minBounds.x + screenPadding, maxBounds.x - screenPadding);
        newPosition.y = Mathf.Clamp(newPosition.y, minBounds.y + screenPadding, maxBounds.y - screenPadding);
        transform.position = newPosition;

        if (mustShoot)
        {
            mustShoot = false;
            Shoot();
        }
    }

    void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.performed += OnMove;
        move.action.started += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
        bomb.action.started += OnBomb;
    }

    void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.performed -= OnMove;
        move.action.started -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
        bomb.action.started -= OnBomb;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext ctx)
    {
        if (GameManager.Instance.IsPaused) return;
        mustShoot = true;
    }

    private void Shoot()
    {
        if (animator != null)
        {
            animator.SetTrigger("Shoot");
        }

        AudioManager.Instance.PlayShoot();

        Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);

        if (hasTripleShot)
        {
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, tripleShotAngle));
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0f, 0f, -tripleShotAngle));
        }
    }

    public void ActivateTripleShot(float duration)
    {
        if (tripleShotCoroutine != null)
        {
            StopCoroutine(tripleShotCoroutine);
        }
        tripleShotCoroutine = StartCoroutine(TripleShotCoroutine(duration));
    }

    IEnumerator TripleShotCoroutine(float duration)
    {
        hasTripleShot = true;
        yield return new WaitForSeconds(duration);
        hasTripleShot = false;
        tripleShotCoroutine = null;
    }

    private void OnBomb(InputAction.CallbackContext ctx)
    {
        if (GameManager.Instance.IsPaused) return;
        if (currentBombs <= 0) return;

        currentBombs--;
        GameManager.Instance.UpdateBombs(currentBombs);
        UseBomb();
    }

    public void AddBomb()
    {
        currentBombs++;
        GameManager.Instance.UpdateBombs(currentBombs);
    }

    private void UseBomb()
    {
        GameManager.Instance.PlayBombFlash();

        Enemy[] enemies = FindObjectsByType<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            enemy.DestroyByBomb();
        }

        EnemyShot[] enemyShots = FindObjectsByType<EnemyShot>();
        foreach (EnemyShot enemyShot in enemyShots)
        {
            Destroy(enemyShot.gameObject);
        }
    }
}