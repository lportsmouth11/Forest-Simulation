using UnityEngine;

public class DeerAgent : AnimalAgent
{
    [Header("Detection")]
    [SerializeField] private float predatorDetectionRange = 6f;
    [SerializeField] private float foodDetectionRange = 6f;

    [Header("Herd Behaviour")]
    [SerializeField] private float herdDistance = 3f;
    [SerializeField] private float herdEnterDistance = 4f;

    [Header("Wandering")]
    [SerializeField] private float wanderRange = 4f;

    [Header("Fleeing")]
    [SerializeField] private float fleeDistance = 6f;
    [SerializeField] private float fleeExitBuffer = 2f;

    [Header("Stuck Detection")]
    [SerializeField] private float stuckTimeLimit = 3f;
    [SerializeField] private float failedFoodCooldown = 5f;

    private Transform fox;
    private Transform food;
    private Transform failedFood;

    private Vector2 wanderTarget;
    private Vector2 fleeTarget;
    private Vector2 foodLastPosition;

    private float foodStuckTimer;
    private float failedFoodTimer;

    private bool wasFleeing;
    private bool isFollowingHerd;

    public Transform CurrentFoodTarget => food;

    private void Start()
    {
        ChooseWanderTarget();
        foodLastPosition = rb.position;
    }

    private void Update()
    {
        FindFox();

        if (failedFoodTimer > 0f)
        {
            failedFoodTimer -= Time.deltaTime;

            if (failedFoodTimer <= 0f)
            {
                failedFood = null;
            }
        }

        FindFood();

        if (CanSeeFox())
        {
            food = null;
            foodStuckTimer = 0f;
            isFollowingHerd = false;

            if (!wasFleeing)
            {
                ChooseFleeTarget();
            }

            wasFleeing = true;

            if (MoveTowards(fleeTarget))
            {
                ChooseFleeTarget();
            }

            return;
        }

        wasFleeing = false;

        if (food != null)
        {
            SearchForFood();
            return;
        }

        FollowHerd();
    }

    private void SearchForFood()
    {
        if (Vector2.Distance(rb.position, food.position) < 0.5f)
        {
            Destroy(food.gameObject);
            food = null;
            foodStuckTimer = 0f;
            StopMoving();
            return;
        }

        float movement = Vector2.Distance(rb.position, foodLastPosition);

        if (movement > 0.01f)
        {
            foodStuckTimer = 0f;
        }
        else
        {
            foodStuckTimer += Time.deltaTime;
        }

        foodLastPosition = rb.position;

        if (foodStuckTimer >= stuckTimeLimit)
        {
            failedFood = food;
            failedFoodTimer = failedFoodCooldown;

            food = null;
            foodStuckTimer = 0f;

            StopMoving();
            return;
        }

        MoveTowards(food.position);
    }

    private void FollowHerd()
    {
        DeerAgent[] deer = FindObjectsByType<DeerAgent>();

        Vector2 herdCentre = Vector2.zero;
        int otherDeerCount = 0;

        foreach (DeerAgent other in deer)
        {
            if (other == this)
            {
                continue;
            }

            herdCentre += (Vector2)other.transform.position;
            otherDeerCount++;
        }

        if (otherDeerCount == 0)
        {
            isFollowingHerd = false;
            Wander();
            return;
        }

        herdCentre /= otherDeerCount;

        Vector2 direction = rb.position - herdCentre;
        float distance = direction.magnitude;

        if (isFollowingHerd)
        {
            if (distance < herdDistance)
            {
                isFollowingHerd = false;
            }
        }
        else if (distance > herdEnterDistance)
        {
            isFollowingHerd = true;
        }

        if (isFollowingHerd && distance > 0.01f)
        {
            direction.Normalize();

            Vector2 target = herdCentre + direction * herdDistance;

            MoveTowards(target);
        }
        else
        {
            Wander();
        }
    }

    private void ChooseFleeTarget()
    {
        Vector2 directionAway = rb.position - (Vector2)fox.position;

        if (directionAway.sqrMagnitude < 0.01f)
        {
            directionAway = Random.insideUnitCircle.normalized;
        }
        else
        {
            directionAway.Normalize();
        }

        fleeTarget = rb.position + directionAway * fleeDistance;
    }

    private void Wander()
    {
        if (MoveTowards(wanderTarget))
        {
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
        DeerAgent[] deer = FindObjectsByType<DeerAgent>();

        float closestDistance = foodDetectionRange;

        foreach (GameObject foodObject in foodObjects)
        {
            if (failedFood != null && foodObject.transform == failedFood)
            {
                continue;
            }

            bool alreadyClaimed = false;

            foreach (DeerAgent other in deer)
            {
                if (other == this || other.CurrentFoodTarget == null)
                {
                    continue;
                }

                if (other.CurrentFoodTarget == foodObject.transform)
                {
                    alreadyClaimed = true;
                    break;
                }
            }

            if (alreadyClaimed)
            {
                continue;
            }

            float distance = Vector2.Distance(
                transform.position,
                foodObject.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                food = foodObject.transform;
                foodLastPosition = rb.position;
                foodStuckTimer = 0f;
            }
        }
    }

    private bool CanSeeFox()
    {
        if (fox == null)
        {
            return false;
        }

        float detectionDistance = wasFleeing
            ? predatorDetectionRange + fleeExitBuffer
            : predatorDetectionRange;

        return Vector2.Distance(transform.position, fox.position) <= detectionDistance;
    }

    private void ChooseWanderTarget()
    {
        Vector2 randomPosition = Random.insideUnitCircle * wanderRange;
        wanderTarget = (Vector2)transform.position + randomPosition;
    }
}
