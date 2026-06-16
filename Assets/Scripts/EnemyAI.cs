using UnityEngine;

[RequireComponent(typeof(UnityEngine.CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public Transform soldier;
    public bool canTargetSoldier;
    public float wanderRadius = 5f;
    public float wanderSpeed = 1.5f;
    public float chaseSpeed = 3f;
    public float detectionRange = 8f;
    public float attackRange = 1.5f;
    public float rangedAttackRange = 14f;
    public int attackDamage = 1;
    public float attackCooldown = 0.4f;
    public bool useOutpostGate = true;
    public Vector3 outpostGatePosition = new Vector3(0f, 0f, 9.5f);
    public Vector3 outpostMinBounds = new Vector3(-4.5f, 0f, 10f);
    public Vector3 outpostMaxBounds = new Vector3(4.5f, 0f, 21.5f);
    public float obstacleCheckDistance = 1.8f;
    public float obstacleSideStepTime = 0.8f;

    private Vector3 startPosition;
    private Vector3 wanderTarget;
    private Vector3 lastPosition;
    private Vector3 sideStepDirection;
    private float nextAttackTime;
    private float stuckTimer;
    private float sideStepUntilTime;
    private PlayerHealth playerHealth;
    private InjuredSoldierHealth soldierHealth;
    private UnityEngine.CharacterController controller;
    private SoldierAnimationDriver animationDriver;

    private void Start()
    {
        controller = GetComponent<UnityEngine.CharacterController>();
        animationDriver = GetComponent<SoldierAnimationDriver>();
        startPosition = transform.position;
        lastPosition = transform.position;

        if (player == null)
        {
            FindPlayer();
        }

        PickNewWanderTarget();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            Wander();
            return;
        }

        Transform target = GetCurrentTarget();
        float distanceToPlayer = Vector3.Distance(transform.position, target.position);

        bool canShootTarget = CanShootTarget(target, distanceToPlayer);

        if (distanceToPlayer <= attackRange)
        {
            AttackTarget(target);
        }
        else if (distanceToPlayer <= detectionRange)
        {
            if (canShootTarget)
            {
                AttackTarget(target);
            }

            ChaseTarget(target);
        }
        else
        {
            Wander();
        }
    }

    private void Wander()
    {
        MoveTowards(wanderTarget, wanderSpeed);

        if (Vector3.Distance(transform.position, wanderTarget) < 0.3f)
        {
            PickNewWanderTarget();
        }
    }

    private void ChaseTarget(Transform target)
    {
        Vector3 targetPosition = target.position;

        if (useOutpostGate && IsInsideOutpost(target.position) && !IsInsideOutpost(transform.position))
        {
            targetPosition = outpostGatePosition;
        }

        MoveTowards(targetPosition, chaseSpeed);
    }

    private void AttackTarget(Transform target)
    {
        LookAtTarget(target.position);

        if (Time.time < nextAttackTime)
        {
            return;
        }

        if (target == soldier)
        {
            AttackSoldier();
        }
        else
        {
            AttackPlayer();
        }

        if (animationDriver != null)
        {
            animationDriver.PlayShoot();
        }

        nextAttackTime = Time.time + attackCooldown;
    }

    private void AttackPlayer()
    {
        if (playerHealth == null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            playerHealth = player.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            playerHealth = player.GetComponentInChildren<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackDamage);
        }
        else
        {
            Debug.Log(gameObject.name + " tried to attack, but PlayerHealth was not found.");
        }
    }

    private void AttackSoldier()
    {
        if (soldierHealth == null && soldier != null)
        {
            soldierHealth = soldier.GetComponent<InjuredSoldierHealth>();
        }

        if (soldierHealth == null && soldier != null)
        {
            soldierHealth = soldier.GetComponentInParent<InjuredSoldierHealth>();
        }

        if (soldierHealth != null)
        {
            soldierHealth.TakeDamage(attackDamage);
        }
        else
        {
            AttackPlayer();
        }
    }

    private Transform GetCurrentTarget()
    {
        if (!canTargetSoldier || soldier == null)
        {
            return player;
        }

        float playerDistance = Vector3.Distance(transform.position, player.position);
        float soldierDistance = Vector3.Distance(transform.position, soldier.position);

        if (soldierDistance < playerDistance * 0.85f)
        {
            return soldier;
        }

        return player;
    }

    private void MoveTowards(Vector3 target, float speed)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 0.1f)
        {
            return;
        }

        Vector3 moveDirection = GetMoveDirection(direction.normalized);
        Vector3 movement = moveDirection * speed * Time.deltaTime;

        if (controller != null)
        {
            controller.Move(movement);
        }
        else
        {
            transform.position += movement;
        }

        LookAtTarget(target);
        UpdateStuckState(direction.normalized);
    }

    private Vector3 GetMoveDirection(Vector3 desiredDirection)
    {
        if (Time.time < sideStepUntilTime)
        {
            return (desiredDirection + sideStepDirection * 0.9f).normalized;
        }

        Vector3 rayStart = transform.position + Vector3.up * 0.8f;

        if (!Physics.SphereCast(rayStart, 0.35f, desiredDirection, out RaycastHit hit, obstacleCheckDistance))
        {
            return desiredDirection;
        }

        if (hit.collider.GetComponent<PlayerHealth>() != null ||
            hit.collider.GetComponentInParent<PlayerHealth>() != null ||
            hit.collider.GetComponentInChildren<PlayerHealth>() != null ||
            hit.collider.GetComponent<EnemyAI>() != null)
        {
            return desiredDirection;
        }

        Vector3 right = Vector3.Cross(Vector3.up, desiredDirection).normalized;
        Vector3 left = -right;

        float rightClearance = GetClearance(rayStart, right);
        float leftClearance = GetClearance(rayStart, left);

        sideStepDirection = rightClearance >= leftClearance ? right : left;
        sideStepUntilTime = Time.time + obstacleSideStepTime;

        return (desiredDirection + sideStepDirection).normalized;
    }

    private float GetClearance(Vector3 rayStart, Vector3 direction)
    {
        if (Physics.SphereCast(rayStart, 0.3f, direction, out RaycastHit hit, 2.5f))
        {
            return hit.distance;
        }

        return 2.5f;
    }

    private void UpdateStuckState(Vector3 desiredDirection)
    {
        float movedDistance = Vector3.Distance(transform.position, lastPosition);

        if (movedDistance < 0.02f)
        {
            stuckTimer += Time.deltaTime;
        }
        else
        {
            stuckTimer = 0f;
        }

        if (stuckTimer > 0.7f)
        {
            sideStepDirection = Vector3.Cross(Vector3.up, desiredDirection).normalized;

            if (Random.value > 0.5f)
            {
                sideStepDirection = -sideStepDirection;
            }

            sideStepUntilTime = Time.time + obstacleSideStepTime;
            stuckTimer = 0f;
        }

        lastPosition = transform.position;
    }

    private void LookAtTarget(Vector3 target)
    {
        Vector3 lookDirection = target - transform.position;
        lookDirection.y = 0f;

        if (lookDirection == Vector3.zero)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(lookDirection);
    }

    private void PickNewWanderTarget()
    {
        Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
        wanderTarget = startPosition + new Vector3(randomCircle.x, 0f, randomCircle.y);
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
            return;
        }

        playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth != null)
        {
            player = playerHealth.transform;
        }
    }

    private bool IsInsideOutpost(Vector3 position)
    {
        return position.x >= outpostMinBounds.x &&
            position.x <= outpostMaxBounds.x &&
            position.z >= outpostMinBounds.z &&
            position.z <= outpostMaxBounds.z;
    }

    private bool CanShootTarget(Transform target, float distanceToTarget)
    {
        if (distanceToTarget > rangedAttackRange)
        {
            return false;
        }

        Vector3 rayStart = transform.position + Vector3.up;
        Vector3 rayTarget = target.position + Vector3.up;
        Vector3 direction = rayTarget - rayStart;

        RaycastHit[] hits = Physics.RaycastAll(rayStart, direction.normalized, rangedAttackRange);
        System.Array.Sort(hits, (firstHit, secondHit) => firstHit.distance.CompareTo(secondHit.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject == gameObject)
            {
                continue;
            }

            if (hit.collider.GetComponent<PlayerHealth>() != null ||
                hit.collider.GetComponentInParent<PlayerHealth>() != null ||
                hit.collider.GetComponentInChildren<PlayerHealth>() != null ||
                hit.collider.GetComponent<InjuredSoldierHealth>() != null ||
                hit.collider.GetComponentInParent<InjuredSoldierHealth>() != null ||
                hit.collider.GetComponentInChildren<InjuredSoldierHealth>() != null)
            {
                return true;
            }

            return false;
        }

        return distanceToTarget <= rangedAttackRange;
    }
}
