using UnityEngine.AI;
using UnityEngine;
//using static UnityEditor.Experimental.GraphView.GraphView;
//using static UnityEngine.GraphicsBuffer;
//using Unity.Services.Analytics.Internal;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private LayerMask _playermask;
    [SerializeField] private float _sightRange;
    [SerializeField] private float _walkRange;
    [SerializeField] private GameObject _gun;

    public bool isStop;

    private NavMeshAgent _enemyAgent;
    private Vector3 _walkPoint;
    private bool _walkPointSet;
    private void Awake()
    {
        isStop = false;
        _enemyAgent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (isStop) {
            _enemyAgent.speed = 0.0f;
            _gun.GetComponent<Animator>().SetBool("IsStop", true);
            return; }
        if (IsPlayerInSight()) MoveToTarget(_playerTransform.position);
        else Patrol();
    }
    private void MoveToTarget(Vector3 target)
    {
        _enemyAgent.SetDestination(target);
    }
    private bool IsPlayerInSight()
    {
        Vector3 direction = _playerTransform.position - transform.position;
        Debug.DrawLine(transform.position, transform.position + direction.normalized * _sightRange, Color.magenta);
        Debug.DrawLine(transform.position + Vector3.up, transform.position + direction.normalized * direction.magnitude,
        Color.blue);
        bool player = Physics.Raycast(transform.position, direction, _sightRange, _playermask);
        bool obstacle = Physics.Raycast(transform.position, direction, direction.magnitude, ~_playermask);
        return !(!player | obstacle); // инверсия импликации
    }
    private void Patrol()
    {
        Vector3 directionToPoint = _walkPoint - transform.position;
        if (directionToPoint.magnitude < 1f)
        {
            _walkPointSet = false;
        }
        if (_walkPointSet) MoveToTarget(_walkPoint);
        else SearchPoint();
    }
    private void SearchPoint()
    {
        float randomOffsetX = Random.Range(-_walkRange, _walkRange);
        float randomOffsetZ = Random.Range(-_walkRange, _walkRange);
        _walkPoint = new Vector3(transform.position.x + randomOffsetX, transform.position.y, transform.position.z + randomOffsetZ);
        NavMeshPath path = new NavMeshPath();
        _enemyAgent.CalculatePath(_walkPoint, path);
        if (path.status == NavMeshPathStatus.PathComplete)
        {
            _walkPointSet = true;
            Debug.DrawLine(_walkPoint, _walkPoint + Vector3.up, Color.green,
            3f);
        }
        else
            Debug.DrawLine(_walkPoint, _walkPoint + Vector3.up, Color.red, 3f);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _sightRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(_walkRange * 2, transform.position.y, _walkRange * 2));
    }
}