using UnityEngine;

public class EnemyKamikaze : Enemy
{
    [Header("Kamikaze")]
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float chaseTime = 2.5f;

    private Transform player;
    private float chaseTimer = 0f;
    private Vector3 lastDirection = Vector3.down;

    protected override void Start()
    {
        base.Start();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    protected override void Move()
    {
        chaseTimer += Time.deltaTime;

        if (player != null && player.gameObject.activeInHierarchy && chaseTimer < chaseTime)
        {
            Vector3 previousPosition = transform.position;
            transform.position = Vector3.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);

            Vector3 movement = transform.position - previousPosition;
            if (movement.sqrMagnitude > 0.0001f)
            {
                lastDirection = movement.normalized;
            }
        }
        else
        {
            transform.position += lastDirection * chaseSpeed * Time.deltaTime;
        }
    }

    public override void SetSpeedMultiplier(float multiplier)
    {
        base.SetSpeedMultiplier(multiplier);
        chaseSpeed *= multiplier;
    }
}