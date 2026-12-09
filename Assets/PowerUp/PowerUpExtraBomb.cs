using UnityEngine;

public class PowerUpExtraBomb : PowerUp
{
    protected override void Apply(GameObject player)
    {
        player.GetComponent<TwinBee>().AddBomb();
    }
}