using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Energy")]
    public float maxEnergy = 100f;
    public float currentEnergy = 100f;

    [Header("Drain")]
    public float drainPerSecond = 20f;

    void Start()
    {
        currentEnergy = maxEnergy;
    }

    void Update()
    {
        DrainEnergy();
    }

    // Постепенно расходуем энергию игрока
    void DrainEnergy()
    {
        currentEnergy -= drainPerSecond * Time.deltaTime;

        currentEnergy = Mathf.Clamp(
            currentEnergy,
            0,
            maxEnergy
        );

        if (currentEnergy <= 0)
        {
            Die();
        }
    }

    // Пополнение энергии
    public void AddEnergy(float amount)
    {
        currentEnergy += amount;

        currentEnergy = Mathf.Clamp(
            currentEnergy,
            0,
            maxEnergy
        );

        Debug.Log("Energy: " + currentEnergy);
    }

    // Уменьшение энергии при столкновении с препятствиями
    public void RemoveEnergy(float amount)
    {
        currentEnergy -= amount;

        currentEnergy = Mathf.Clamp(
            currentEnergy,
            0,
            maxEnergy
        );
    }

    // Завершение игры при полном расходе энергии
    void Die()
    {
        GameManager.instance.GameOver();
    }
}