using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Forward Movement")]
    public float forwardSpeed = 10f;

    [Header("Lane Movement")]
    public float laneDistance = 3f;
    public float laneChangeSpeed = 10f;

    private int currentLane = 1;

    private Vector3 targetPosition;

    // Параметры режима полета
    private bool isFlying;
    private float flyTimer;
    private float groundY;

    public float flyHeight = 5f;

    void Start()
    {
        targetPosition = transform.position;
        groundY = transform.position.y;
    }

    void Update()
    {
        MoveForward();

        HandleInput();

        MoveLane();

        // Обработка режима полета
        if (isFlying)
        {
            flyTimer -= Time.deltaTime;

            Vector3 pos = transform.position;
            pos.y = groundY + flyHeight;
            transform.position = pos;

            if (flyTimer <= 0)
            {
                isFlying = false;
            }
        }
        else
        {
            Vector3 pos = transform.position;
            pos.y = groundY;
            transform.position = pos;
        }
    }

    // Движение игрока вперед
    void MoveForward()
    {
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);
    }

    // Обработка смены дорожек
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (currentLane > 0)
            {
                currentLane--;
                UpdateTargetPosition();
            }
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            if (currentLane < 2)
            {
                currentLane++;
                UpdateTargetPosition();
            }
        }
    }

    // Обновление целевой позиции игрока
    void UpdateTargetPosition()
    {
        float targetX = (currentLane - 1) * laneDistance;

        targetPosition = new Vector3(
            targetX,
            transform.position.y,
            transform.position.z
        );
    }

    // Плавное перемещение между дорожками
    void MoveLane()
    {
        Vector3 movePosition = new Vector3(
            targetPosition.x,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            movePosition,
            laneChangeSpeed * Time.deltaTime
        );
    }

    // Активация режима полета
    public void ActivateFlying(float duration)
    {
        isFlying = true;
        flyTimer = duration;
    }

    // Изменение скорости игрока
    public void SetSpeed(float newSpeed)
    {
        forwardSpeed = newSpeed;
    }
}