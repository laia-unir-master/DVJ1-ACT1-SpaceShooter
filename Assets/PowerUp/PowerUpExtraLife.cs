using UnityEngine;

public class PowerUpExtraLife : PowerUp
{
    protected override void Apply(GameObject player)
    {
        player.GetComponent<PlayerHealth>().AddLife();
    }
}