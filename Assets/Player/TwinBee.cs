using UnityEngine;
using UnityEngine.InputSystem;

public class TwinBee : MonoBehaviour
{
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

    void Awake()
    {

    }

    void Start()
    {

    }

    void Update()
    {
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;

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