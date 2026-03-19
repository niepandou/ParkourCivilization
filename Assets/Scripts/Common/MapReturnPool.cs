using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapReturnPool : MonoBehaviour
{
    [SerializeField] private float backSafeX = 30; //距离玩家的安全距离
    private Collider2D collider;
    [SerializeField] private string tileType;

    private void Awake()
    {
        collider = GetComponent<CompositeCollider2D>();
    }

    private void Update()
    {
        if (this.gameObject.activeSelf &&
            this.transform.position.x + collider.bounds.size.x / 2 + backSafeX <
            PlayerController.Instance.transform.position.x)
        {
            MapManager.Instance.ReturnObject(tileType, this.gameObject);
        }
    }
}