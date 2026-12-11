using UnityEngine;

public class FoxAgent : AnimalAgent
{
    private enum FoxState
    {
        Wandering,
        Searching,
        Hunting,
        Resting
    }

    [Header("Detection")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float attackRange = 0.8f;

    [Header("Energy")]
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energy = 100f;
    [SerializeField] private float energyDrain = 10f;
    [SerializeField] private float energyRecovery = 20f;

    [Header("Wandering")]
    [SerializeField] private float wanderRange = 5f;

    private FoxState currentState = FoxState.Wandering;
    private Transform rabbit;
    private Vector2 lastKnownPosition;
    private Vector2 wanderTarget;

    private void Start()
    {
        ChooseWanderTarget();
    }

    private void Update()
    {
        GameObject rabbitObject = GameObject.FindGameObjectWithTag("Rabbit");

        rabbit = rabbitObject != null ? rabbitObject.transform : null;

        switch (currentState)
        {
            case FoxState.Wandering:
                Wandering();
                break;

            case FoxState.Searching:
                Searching();
                break;

            case FoxState.Hunting:
                Hunting();
                break;

            case FoxState.Resting:
                Resting();
                break;
        }
    }

    private void Wandering()
    {
        if (CanSeeRabbit())
        {
            currentState = FoxState.Hunting;
            return;
        }

        if (MoveTowards(wanderTarget))
        {
            ChooseWanderTarget();
        }
    }

    private void Searching()
    {
        if (CanSeeRabbit())
        {
            currentState = FoxState.Hunting;
            return;
        }

        if (MoveTowards(lastKnownPosition))
        {
            currentState = FoxState.Wandering;
            ChooseWanderTarget();
        }
    }

    private void Hunting()
    {
        if (energy <= 0f)
        {
            currentState = FoxState.Resting;
            StopMoving();
            return;
        }

        if (CanSeeRabbit())
        {
            lastKnownPosition = rabbit.position;

            float distance = Vector2.Distance(transform.position, rabbit.position);

            if (distance <= attackRange)
            {
                Destroy(rabbit.gameObject);
                StopMoving();
                currentState = FoxState.Resting;
                return;
            }

            MoveTowards(rabbit.position);
            energy -= energyDrain * Time.deltaTime;
        }
        else
        {
            currentState = FoxState.Searching;
        }
    }

    private void Resting()
    {
        StopMoving();

        energy += energyRecovery * Time.deltaTime;
        energy = Mathf.Clamp(energy, 0f, maxEnergy);

        if (energy >= maxEnergy)
        {
            currentState = FoxState.Wandering;
            ChooseWanderTarget();
        }
    }

    private bool CanSeeRabbit()
    {
        if (rabbit == null)
        {
            return false;
        }

        return Vector2.Distance(transform.position, rabbit.position) <= detectionRange;
    }

    private void ChooseWanderTarget()
    {
        Vector2 randomPosition = Random.insideUnitCircle * wanderRange;
        wanderTarget = (Vector2)transform.position + randomPosition;
    }
}
