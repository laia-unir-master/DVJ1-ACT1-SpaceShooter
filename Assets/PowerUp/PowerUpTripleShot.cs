using UnityEngine;

public class PowerUpTripleShot : PowerUp
{
    [SerializeField] private float duration = 6f;

    protected override void Apply(GameObject player)
    {
        player.GetComponent<TwinBee>().ActivateTripleShot(duration);
    }
}