using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collect : MonoBehaviour
{
    public GameObject coin;
    public GameObject PS;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            coin.SetActive(false);
            PS.SetActive(true);
        }
    }
}
