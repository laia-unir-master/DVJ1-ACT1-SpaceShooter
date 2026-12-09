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

    [Space]
    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    Vector2 rawMovement;
    bool mustShoot = false;

    Vector2 minBounds;
    Vector2 maxBounds;

    void Start()
    {
        Camera mainCamera = Camera.main;
        minBounds = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        maxBounds = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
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
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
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
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnShot(InputAction.CallbackContext ctx)
    {
        mustShoot = true;
    }
}