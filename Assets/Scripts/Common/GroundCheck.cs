using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [Header("地面检测")]
    [SerializeField] private float groundCheckDistance = 0.2f;  // 检测距离
    [SerializeField] private LayerMask groundLayer;            // 地面层级
    [SerializeField] private Transform groundCheckPoint;       // 检测点位置
    
    private bool isGrounded = true;  // 是否在地面上

    private void Update()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        // 如果没有设置检测点，使用脚底位置
        Vector3 checkPosition = groundCheckPoint != null 
            ? groundCheckPoint.position 
            : transform.position;
        
        // 向下发射射线
        RaycastHit2D hit = Physics2D.Raycast(
            checkPosition,          // 起点
            Vector2.down,           // 方向：向下
            groundCheckDistance,    // 距离
            groundLayer             // 检测的层级
        );
        // 如果有碰撞，说明在地面上
        isGrounded = hit.collider != null;
        
        
    }

    private void OnDrawGizmos()
    {
        // 绘制检测射线
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawRay(
            groundCheckPoint != null ? groundCheckPoint.position : transform.position,
            Vector2.down * groundCheckDistance
        );
    }

    /// <summary>
    /// 检测是否接触地面
    public bool IsGrounded()
    {
        return isGrounded;
    }
}
