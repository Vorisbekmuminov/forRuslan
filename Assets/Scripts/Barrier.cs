using UnityEngine;

public class Barrier : MonoBehaviour
{
    public float damage = 20f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerEnergy energy =
            other.GetComponent<PlayerEnergy>();

        if (energy != null)
        {
            energy.RemoveEnergy(damage);

            Destroy(gameObject);    
        }
    }
}