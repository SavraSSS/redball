using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunIdle : MonoBehaviour
{
    [SerializeField] private GameObject _gun;
    [SerializeField] private GameObject _gunPanel;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            _gun.SetActive(true);
            _gun.GetComponent<Animator>().SetTrigger("IsStart");
            _gunPanel.SetActive(true);
            Destroy(gameObject);
        }
    }
}
