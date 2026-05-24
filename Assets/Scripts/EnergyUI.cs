using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    public PlayerEnergy playerEnergy;

    public Image energyFill;

    void Update()
    {
        energyFill.fillAmount =
            playerEnergy.currentEnergy /
            playerEnergy.maxEnergy;
    }
}