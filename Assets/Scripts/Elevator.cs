using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform _tr;
    [SerializeField] private Vector3 _target;
    [SerializeField] private Vector3 _start;
    [SerializeField] private GameObject _blockCollider;

    private bool isUp;

    private void Start()
    {
        isUp = false;
        _tr = GetComponent<Transform>();
    }
    private void Update()
    {
        if (isUp)
        {
            _tr.position = Vector3.MoveTowards(_tr.position, _target, Time.deltaTime * _speed);
            _blockCollider.SetActive(true);
        }
        if (_tr.position == _target) _blockCollider.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        isUp = other.CompareTag("Player");
    }
}
