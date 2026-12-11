using UnityEngine;

public class RabbitAgent : AnimalAgent
{
    private enum RabbitState
    {
        Wandering,
        SearchingFood,
        Fleeing,
        Hiding
    }

    [Header("Detection")]
    [SerializeField] private float predatorDetectionRange = 5f;
    [SerializeField] private float foodDetectionRange = 6f;

    [Header("Wandering")]
    [SerializeField] private float wanderRange = 4f;

    [Header("Hiding")]
    [SerializeField] private float hidingDistance = 4f;

    private RabbitState currentState = RabbitState.Wandering;
    private Transform fox;
    private Transform food;
    private Vector2 wanderTarget;
    private Vector2 hidingTarget;

    private void Start()
    {
        ChooseWanderTarget();
    }

    private void Update()
    {
        FindFox();
        FindFood();

        switch (currentState)
        {
            case RabbitState.Wandering:
                Wandering();
                break;

            case RabbitState.SearchingFood:
                SearchingFood();
                break;

            case RabbitState.Fleeing:
                Fleeing();
                break;

            case RabbitState.Hiding:
                Hiding();
                break;
        }
    }

    private void Wandering()
    {
        if (CanSeeFox())
        {
            BeginFleeing();
            return;
        }

        if (food != null)
        {
            currentState = RabbitState.SearchingFood;
            return;
        }

        if (MoveTowards(wanderTarget))
        {
            ChooseWanderTarget();
        }
    }

    private void SearchingFood()
    {
        if (CanSeeFox())
        {
            BeginFleeing();
            return;
        }

        if (food == null)
        {
            currentState = RabbitState.Wandering;
            ChooseWanderTarget();
            return;
        }

        MoveTowards(food.position);

        if (Vector2.Distance(rb.position, food.position) < 0.5f)
        {
            Destroy(food.gameObject);
            food = null;
            StopMoving();

            currentState = RabbitState.Wandering;
            ChooseWanderTarget();
        }
    }

    private void BeginFleeing()
    {
        currentState = RabbitState.Fleeing;

        Vector2 directionAway = rb.position - (Vector2)fox.position;

        if (directionAway.sqrMagnitude < 0.01f)
        {
            directionAway = Random.insideUnitCircle.normalized;
        }
        else
        {
            directionAway.Normalize();
        }

        hidingTarget = rb.position + directionAway * hidingDistance;
        food = null;
    }

    private void Fleeing()
    {
        if (!CanSeeFox())
        {
            currentState = RabbitState.Wandering;
            ChooseWanderTarget();
            return;
        }

        if (MoveTowards(hidingTarget))
        {
            currentState = RabbitState.Hiding;
            StopMoving();
        }
    }

    private void Hiding()
    {
        StopMoving();

        if (!CanSeeFox())
        {
            currentState = RabbitState.Wandering;
            ChooseWanderTarget();
        }
    }

    private void FindFox()
    {
        GameObject foxObject = GameObject.FindGameObjectWithTag("Fox");
        fox = foxObject != null ? foxObject.transform : null;
    }

    private void FindFood()
    {
        if (food != null)
        {
            return;
        }

        GameObject[] foodObjects = GameObject.FindGameObjectsWithTag("FoodSource");

        float closestDistance = foodDetectionRange;

        foreach (GameObject foodObject in foodObjects)
        {
            float distance = Vector2.Distance(
                transform.position,
                foodObject.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                food = foodObject.transform;
            }
        }
    }

    private bool CanSeeFox()
    {
        if (fox == null)
        {
            return false;
        }

        return Vector2.Distance(transform.position, fox.position) <= predatorDetectionRange;
    }

    private void ChooseWanderTarget()
    {
        Vector2 randomPosition = Random.insideUnitCircle * wanderRange;
        wanderTarget = (Vector2)transform.position + randomPosition;
    }
}
