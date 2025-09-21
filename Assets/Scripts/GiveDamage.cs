using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveDamage : MonoBehaviour
{
    public GameObject _enemyPS;
    public static int _enemyCount = 7;
    private void Start()
    {
        StartCoroutine(BulletDestroy());
    }
    private void Update()
    {

    }
    public int GetCount()
    {
        return _enemyCount;
    }
    IEnumerator BulletDestroy()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
    //IEnumerator ObjectDestroy(GameObject obj)
    //{
    //    yield return new WaitForSeconds(5f);
    //    Destroy(obj);
    //}

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            _enemyCount -= 1;
            other.GetComponent<SphereCollider>().enabled = false;
            other.GetComponent<Rigidbody>().velocity = Vector3.zero;
            other.GetComponent<Rigidbody>().isKinematic = true;
            other.GetComponent<EnemyController>().isStop = true;
            other.GetComponent<Animator>().SetTrigger("IsDead");
            //StartCoroutine(ObjectDestroy(other.gameObject));
        }
    }
}
