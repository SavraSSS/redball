using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.SceneManagement;

public class Teleport : MonoBehaviour
{
    public GameObject PS;
    public GameObject FinalPS;
    public GameObject player;
    public GameObject img;
    public Camera camera;

    [SerializeField] private GameObject _door;
    [SerializeField] private GameObject _bullet;
    [SerializeField] private bool _isBullet;

    private void Update()
    {
        if (_isBullet)
        {
            if (_bullet.GetComponent<GiveDamage>().GetCount() == 0)
            {
                _door.GetComponent<Animator>().SetBool("IsOpen", true);
            }
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        if (other.CompareTag("Respawn"))
        {
            GetComponent<SphereCollider>().enabled = false;
            GetComponent<Rigidbody>().isKinematic = true;
            player.SetActive(false);
            PS.SetActive(true);
            Invoke("DelayedAction", 2f);
        }
        if (other.CompareTag("Enemy"))
        {
            player.SetActive(false);
            GetComponent<SphereCollider>().enabled = false;
            GetComponent<Rigidbody>().isKinematic = true;
            PS.SetActive(true);
            Invoke("DelayedAction", 2f);
        }
        if (other.CompareTag("Final"))
        {
            player.SetActive(false);
            GetComponent<SphereCollider>().enabled = false;
            GetComponent<Rigidbody>().isKinematic = true;
            FinalPS.SetActive(true);
            img.SetActive(true);
        }
    }
    void DelayedAction()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
