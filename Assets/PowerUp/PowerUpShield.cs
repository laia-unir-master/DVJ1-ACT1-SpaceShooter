using UnityEngine;

public class PowerUpShield : PowerUp
{
    [SerializeField] private float duration = 5f;

    protected override void Apply(GameObject player)
    {
        player.GetComponent<PlayerHealth>().ActivateShield(duration);
    }
}