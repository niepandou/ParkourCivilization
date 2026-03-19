using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    private PlayerInputSystem playerInput;
    [SerializeField] private Animator anim;
    private Rigidbody2D rb;
    private GroundCheck groundCheck;
    
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] float faceDirection = 1;
    [SerializeField] float jumpForce = 12f;
    [SerializeField] private PhysicsMaterial2D groundMaterial;
    [SerializeField] private PhysicsMaterial2D skyMaterial;
    private void Awake()
    {
        Application.targetFrameRate = 180;
        if (Instance == null)
        {
            Instance = this;
        }else
        {
            Destroy(gameObject);
        }

        playerInput = new PlayerInputSystem();
        rb = GetComponent<Rigidbody2D>();
        groundCheck = GetComponentInChildren<GroundCheck>();
    }

    private void OnEnable()
    {
        playerInput.Main.Enable();
        playerInput.Main.Jump.performed += Jump;
    }
    private void OnDisable()
    {
        playerInput.Main.Jump.performed -= Jump;
        playerInput.Main.Disable();
    }

    private void Update()
    {
        Move();
        anim.SetBool("isGround",groundCheck.IsGrounded());
        //动态摩擦力
        ChangeMaterial();
    }

    /// <summary>
    /// 玩家移动逻辑
    /// </summary>
    private void Move()
    {
        Vector2 move = playerInput.Main.HorizontalMove.ReadValue<Vector2>();
        
        float moveDircetion = Mathf.Sign(move.x);
        if(move.x == 0) moveDircetion = 0;
        if (move.x != 0)
        {
            faceDirection = Mathf.Sign(move.x);
            this.transform.localScale = new Vector3(faceDirection, 1, 1);
        }
        
        rb.velocity = new Vector2(moveDircetion * moveSpeed, rb.velocity.y);
        
        anim.SetBool("isMove", moveDircetion!=0?true:false);
    }

    private void Jump(InputAction.CallbackContext callbackContext)
    {
        if (groundCheck.IsGrounded())
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            anim.SetTrigger("Jump");
        }
    }

    private void ChangeMaterial()
    {
        rb.sharedMaterial = groundCheck.IsGrounded() ? groundMaterial : skyMaterial;
    }
}
