using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

    private bool _kicking;

    private float _kickTimer = 0f;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        _rigidbody.linearVelocity = new Vector2(horizontalInput * _speed, _rigidbody.linearVelocity.y);

        //if (Input.GetButtonDown("Jump") && _isGrounded)
        if (Input.GetAxis("Vertical") > 0 && _isGrounded)
        {
            _rigidbody.AddForce(Vector2.up * _jump, ForceMode2D.Impulse);
            _isGrounded = false;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (!_kicking)
            {
                _kickTimer = 0.8f;
                _kicking = true;
                Kick();
            }
        }

        if (_kicking)
        {
            _kickTimer -= Time.deltaTime;
            if (_kickTimer <= 0)
            {
                _kicking = false;
            }
        }

        if (horizontalInput < 0)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (horizontalInput > 0)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }
        _animator.SetBool("walking", horizontalInput >= 0.1f || horizontalInput <= -0.1f);
    }
    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.
        _animator.SetTrigger("Kick");
        // Either activate left or right kick based on character facing
        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }
}
