using UnityEngine;

public class LevelInitializer : MonoBehaviour
{
    [Header("Level Data")]
    public LevelData levelData;

    [Header("Scene References")]
    public SplineConveyor2D conveyor;

    void Awake()
    {
        if (levelData == null || conveyor == null)
        {
            Debug.LogWarning("LevelInitializer: thiếu levelData hoặc conveyor");
            return;
        }

        // Gán cấu hình track từ LevelData xuống Conveyor
        conveyor.maxItemsOnTrack = levelData.trackCapacity;
        conveyor.baseSpeed       = levelData.baseTrackSpeed;

        // Sau này nếu có timer, target… cũng set từ levelData ở đây
    }
}
