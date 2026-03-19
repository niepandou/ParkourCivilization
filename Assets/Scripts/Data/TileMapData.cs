using UnityEngine;

[System.Serializable]
public class TileMapData
{
    public GameObject prefab;      // 地图块预制体
    public int initialPoolSize = 10; // 初始池大小
    public string tileType;        // 类型标识：地面、悬崖等
    public int tileSize;//当前创建总数
    public float weight; //权重
}
public class TileType
{
    public const string GROUND = "Ground";
    public const string CLIFF = "Cliff";
    public const string PLATFORM = "Platform";
    public const string OBSTACLE = "Obstacle";
}