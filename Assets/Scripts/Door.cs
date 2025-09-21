using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator anim;
    public GameObject img;

    public bool flag = false;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (flag && Input.GetKeyDown(KeyCode.E))
        {
            anim.SetTrigger("field");
            img.SetActive(false);
            Destroy(this);
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            img.SetActive(true);
            flag = true;
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            flag = false;
            img.SetActive(false);
        }
    }
}