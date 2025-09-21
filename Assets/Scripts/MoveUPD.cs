using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveUPD : MonoBehaviour
{
    [SerializeField, Range(5f, 20f)] private float _speed;
    private Rigidbody _rb;
    private Vector3 _movement;
    public Transform GroundCheck;
    public float JumpForce = 10f;
    private bool isGrounded;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    public float gravity = -9.8f;
    public Vector3 velocity;
    public GameObject ball;
    private Animator anim;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        anim = ball.GetComponent<Animator>();
    }

    private void Update()
    {
        isGrounded = Physics.CheckSphere(GroundCheck.position, groundDistance, groundMask);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            _rb.AddForce(transform.up * JumpForce);
            anim.SetBool("flag",true);
        }
        else if (isGrounded)
        {
            anim.SetBool("flag",false);
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        _movement = horizontal * transform.right + vertical * transform.forward;
    }

    private void FixedUpdate()
    {
        MoveCharacter(_movement * _speed);
    }


    private void MoveCharacter(Vector3 position)
    {
        _rb.AddForce(position);
    }
}
