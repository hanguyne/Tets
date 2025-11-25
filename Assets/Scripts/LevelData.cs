using UnityEngine;
using static TrackItem;

[System.Serializable]
public class RowData
{
    public ItemColor color = ItemColor.Red;
    public int count = 4;    // luôn 4 item / hàng
}

[System.Serializable]
public class QueueData
{
    public string name = "Queue";
    public RowData[] rows;
}

[CreateAssetMenu(menuName = "Game/Level Data", fileName = "LevelData_")]
public class LevelData : ScriptableObject
{
    [Header("Track config")]
    public int trackCapacity = 40;          // maxItemsOnTrack
    public float baseTrackSpeed = 2f;
    public float timeLimitSeconds = 120f;   // timer cho level

    [Header("Queues (3 queue cố định)")]
    public QueueData[] queues = new QueueData[3];
}
