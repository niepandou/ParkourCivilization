using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;
    [SerializeField] private TileMapData[] tileMapPrefabs; 
    //对象池列表
    private Dictionary<string, Queue<GameObject>> poolDictionary;
    //对象池字典
    private Dictionary<string,TileMapData> tileDataDictionary;
    //对象池创建和使用

    [SerializeField] private Transform mapParent;
    [SerializeField] private float frontEdgeX;//地图当前的最右边位置
    [SerializeField] private float frontSafeX;//玩家距离地图最右边的安全位置
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
        }
        InitializePools();
        frontEdgeX = 0;
    }

    private void InitializePools()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();
        tileDataDictionary = new Dictionary<string, TileMapData>();

        foreach (TileMapData tileMapData in tileMapPrefabs)
        {
            GameObject prefab = Instantiate(tileMapData.prefab);
            prefab.SetActive(false);
            prefab.transform.parent = transform;
            prefab.transform.position = Vector3.zero;
            poolDictionary[tileMapData.tileType] = new Queue<GameObject>();
            poolDictionary[tileMapData.tileType].Enqueue(prefab);
            tileMapData.tileSize++;
            tileDataDictionary[tileMapData.tileType] = tileMapData;
        }
    }

    //获取
    public GameObject GetObject(string tileType)
    {
        if (!tileDataDictionary.ContainsKey(tileType))
        {
            Debug.Log($"对象池中不存在{tileType}");
            return null;
        }

        GameObject obj;
        if (poolDictionary[tileType].Count > 0)
        {
            obj = poolDictionary[tileType].Dequeue();
        }
        else
        {
            obj = Instantiate(tileDataDictionary[tileType].prefab);
            tileDataDictionary[tileType].tileSize++;
        }
        return obj;
    }

    //回收
    public void ReturnObject(string tileType,GameObject obj)
    {
        obj.transform.SetParent(transform);
        obj.SetActive(false);
        obj.transform.position = Vector3.zero;
        //放回对象池当中
        poolDictionary[tileType].Enqueue(obj);
    }
    
    //具体的生成逻辑
    //根据玩家的位置进行判断
    private void Update()
    {
        frontSafeX = PlayerController.Instance.transform.position.x + 30;
        while(frontSafeX > frontEdgeX)
        {
            //检测到前方地图不够用,需要生成地图
            //TODO:生成组合地图,目前只有一个地面地图
            GameObject obj = GetObject("Ground");
            obj.transform.position = new Vector3(frontEdgeX, obj.transform.position.y, obj.transform.position.z);
            obj.SetActive(true);
            obj.transform.parent = mapParent;
            frontEdgeX = obj.transform.position.x + obj.GetComponent<CompositeCollider2D>().bounds.size.x/2;
        }
        //地图的回收,通过地图自己进行判断
    }
}
