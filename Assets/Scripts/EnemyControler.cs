using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SocialPlatforms;

public enum EnemyState
{
    Patrolling,
    Following
}
public class EnemyControler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] routePoints;

    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float losePlayerTimer = 3f;

    [SerializeField] private float ShutDoorMaxChance = 1000f;
    [SerializeField] private float ShutDoorChance = 5f;

    private float CurrentChance;

    private NavMeshAgent _agent;
    private Animator _animator;
    private EnemyState _state = EnemyState.Patrolling;
    private int _currentPatrolIndex;
    private float _waitTimer;
    private bool _isWaiting;
    private float _timeSinceLostPlayer;
    private int randomPoint = 0;

    private GhostEventHandler GEHandler;

    private List<int> ToScount = new();

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        CurrentChance = ShutDoorChance;
    }
    private void Start()
    {
        RefreshPool();
        GotoTheNextPoint();
        GEHandler = GhostEventHandler.Instance;
    }

    void FixedUpdate()
    {
        var distanceToPlayer = Vector3.Distance(player.position, transform.position);

        switch (_state)
        {
            case EnemyState.Patrolling:
                Patrol();
                if (distanceToPlayer <= detectionRange && CanSeePlayer())
                {
                    _state = EnemyState.Following;
                }

                break;

            case EnemyState.Following:
                FollowPlayer();
                if (!CanSeePlayer())
                {
                    _timeSinceLostPlayer += Time.deltaTime;
                    if (_timeSinceLostPlayer >= losePlayerTimer)
                    {
                        _state = EnemyState.Patrolling;
                        RefreshPool();
                        GoToClosestPoint();
                    }
                }
                else
                {
                    float Chance = Random.Range(0, ShutDoorMaxChance);

                    if (Chance <= ShutDoorChance)
                    {
                        Debug.Log("Shut doors");
                        CurrentChance = ShutDoorChance;
                        GEHandler.PassiveDoors();
                    }
                    else
                    {
                        CurrentChance += Time.fixedDeltaTime;
                    }

                        _timeSinceLostPlayer = 0f;
                }

                break;

        }
        Patrol();
    }

    private void Patrol()
    {
        if (_isWaiting) return;
        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }


    }

    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        _agent.isStopped = false;
        GotoTheNextPoint();
        _isWaiting = false;
    }

    private void RefreshPool()
    {
        ToScount.Clear();

        for(int i = 1; i <= routePoints.Count(); i++)
        {
            ToScount.Add(i);
        }
    }

    private void GotoTheNextPoint()
    {

        if (routePoints.Length == 0) return;

        if (ToScount.Count <= 0) RefreshPool();

        randomPoint = ToScount[Random.Range(0, ToScount.Count - 1)];

        ToScount.Remove(randomPoint);

        _agent.SetDestination(routePoints[_currentPatrolIndex].position);
        _currentPatrolIndex = (_currentPatrolIndex + randomPoint) % routePoints.Length;
        
    }

    private void FollowPlayer()
    {
        _agent.SetDestination(player.position);
    }

    private bool CanSeePlayer()
    {
        
        return IsFacingPlayer() && HasClearPathToPlayer();
    }

    private bool IsFacingPlayer()
    {
        var dirToPlayer = (player.position - transform.position).normalized;
        var angle = Vector3.Angle(transform.forward, dirToPlayer);
        return angle <= viewAngle / 2f;
    }

    private bool HasClearPathToPlayer()
    {
        var dirToPlayer = player.position - transform.position;
        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, dirToPlayer.magnitude))
        {
            return hit.transform == player;
        }

        return true;
    }

    private void GoToClosestPoint()
    {
        var closestIndex = 0;
        var closestDistance = float.MaxValue;

        for (var i = 0; i < routePoints.Length; i++)
        {
            var distance = Vector3.Distance(transform.position, routePoints[i].position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        _currentPatrolIndex = closestIndex;
        _agent.SetDestination(routePoints[_currentPatrolIndex].position);
    }
}
