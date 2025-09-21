using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _speed;
    [SerializeField] private Transform _bulletPoint;
    [SerializeField] private TMP_Text _bulletCount;

    private float _counter;

    private void Start()
    {
        _counter = 10;
    }
    private void Update()
    {
        _bulletCount.text = _counter.ToString();
        if (Input.GetMouseButtonDown(0) && _counter > 0) Shoot();
        else if (_counter == 0 && Input.GetKeyDown(KeyCode.R)) StartCoroutine(Reload());
    }
    private void Shoot()
    {
        _counter -= 1;
        GameObject bullet = Instantiate(_bulletPrefab, _bulletPoint.position, _bulletPoint.rotation);
        bullet.GetComponent<Rigidbody>().AddForce(_bulletPoint.forward * _speed, ForceMode.Impulse);
    }
    IEnumerator Reload()
    {
        GetComponent<Animator>().SetTrigger("IsReload");
        yield return new WaitForSeconds(1.5f);
        _counter = 10;
    }
}
