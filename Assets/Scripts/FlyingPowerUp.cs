using UnityEngine;

public class FlyingPowerUp : MonoBehaviour
{
    public float flyDuration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.ActivateFlying(flyDuration);

            Destroy(gameObject);
        }
    }
}