using System.Collections.Generic;
using UnityEngine;

public class AnimalAgent : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Movement Boundaries")]
    [SerializeField] private Vector2 minBounds = new Vector2(-10.5f, -5.5f);
    [SerializeField] private Vector2 maxBounds = new Vector2(10.5f, 5.5f);

    [Header("Pathfinding")]
    [SerializeField] private float waypointDistance = 0.15f;
    [SerializeField] private float pathUpdateDistance = 0.75f;

    [Header("Stuck Detection")]
    [SerializeField] private float stuckTime = 0.75f;
    [SerializeField] private float movementThreshold = 0.01f;

    protected Rigidbody2D rb;
    protected Vector2 movementDirection;

    private List<Vector2> currentPath;
    private int currentWaypoint;
    private Vector2 lastPathTarget;
    private bool hasPath;

    private Vector2 lastPosition;
    private float stuckTimer;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lastPosition = rb.position;

        SetupAnimalCollisions();
    }

    private void SetupAnimalCollisions()
    {
        AnimalAgent[] animals = FindObjectsByType<AnimalAgent>();

        Collider2D ownCollider = GetComponent<Collider2D>();

        foreach (AnimalAgent animal in animals)
        {
            if (animal == this)
            {
                continue;
            }

            Collider2D otherCollider = animal.GetComponent<Collider2D>();

            if (ownCollider != null && otherCollider != null)
            {
                Physics2D.IgnoreCollision(ownCollider, otherCollider);
            }
        }
    }

    protected virtual void FixedUpdate()
    {
        Vector2 nextPosition = rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime;

        nextPosition.x = Mathf.Clamp(nextPosition.x, minBounds.x, maxBounds.x);
        nextPosition.y = Mathf.Clamp(nextPosition.y, minBounds.y, maxBounds.y);

        rb.MovePosition(nextPosition);

        if (movementDirection.sqrMagnitude > 0.01f)
        {
            float distanceMoved = Vector2.Distance(rb.position, lastPosition);

            if (distanceMoved < movementThreshold)
            {
                stuckTimer += Time.fixedDeltaTime;
            }
            else
            {
                stuckTimer = 0f;
            }

            if (stuckTimer >= stuckTime)
            {
                currentPath = null;
                hasPath = false;
                movementDirection = Vector2.zero;
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }

        lastPosition = rb.position;
    }

    protected bool MoveTowards(Vector2 target)
    {
        target.x = Mathf.Clamp(target.x, minBounds.x, maxBounds.x);
        target.y = Mathf.Clamp(target.y, minBounds.y, maxBounds.y);

        if (!hasPath || Vector2.Distance(lastPathTarget, target) >= pathUpdateDistance)
        {
            CalculatePath(target);
        }

        return FollowPath();
    }

    private void CalculatePath(Vector2 target)
    {
        if (GridManager.Instance == null || AStarPathfinding.Instance == null)
        {
            movementDirection = Vector2.zero;
            hasPath = false;
            return;
        }

        currentPath = AStarPathfinding.Instance.FindPath(rb.position, target);

        lastPathTarget = target;
        currentWaypoint = 0;
        hasPath = currentPath != null && currentPath.Count > 0;

        if (!hasPath)
        {
            movementDirection = Vector2.zero;
        }
    }

    private bool FollowPath()
    {
        if (!hasPath || currentPath == null)
        {
            movementDirection = Vector2.zero;
            return false;
        }

        while (currentWaypoint < currentPath.Count)
        {
            Vector2 waypoint = currentPath[currentWaypoint];

            if (Vector2.Distance(rb.position, waypoint) > waypointDistance)
            {
                movementDirection = (waypoint - rb.position).normalized;
                return false;
            }

            currentWaypoint++;
        }

        movementDirection = Vector2.zero;
        currentPath = null;
        hasPath = false;

        return true;
    }

    protected void StopMoving()
    {
        movementDirection = Vector2.zero;
        currentPath = null;
        hasPath = false;
        stuckTimer = 0f;
    }
}
