using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animators : MonoBehaviour
{
    private Animator anim;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void changeAnim()
    {
        int numb = Random.Range(1, 4);
        anim.SetInteger("field", numb);
    }
}
