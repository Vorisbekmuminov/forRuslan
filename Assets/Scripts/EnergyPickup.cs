using UnityEngine;

public class EnergyPickup : MonoBehaviour
{
    public float energyAmount = 20f;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TOUCH: " + other.name);

        PlayerEnergy energy = other.GetComponent<PlayerEnergy>();

        if (energy != null)
        {
            energy.AddEnergy(energyAmount);
            Destroy(gameObject);
        }
    }
}