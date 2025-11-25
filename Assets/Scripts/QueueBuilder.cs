using UnityEngine;

public class QueueBuilder : MonoBehaviour
{
    [Header("Level Data")]
    public LevelData levelData;
    public int queueIndex = 0;      // 0 = Queue A, 1 = B, 2 = C

    [Header("References")]
    public Transform rowsRoot;      // rỗng, nơi chứa các Row
    public GameObject itemPrefab;   // TrackItem prefab
    public float itemSpacing = 0.5f;
    public float rowSpacing = 0.5f;

    void Awake()
    {
        BuildFromLevelData();
    }

    public void BuildFromLevelData()
    {
        if (levelData == null)
        {
            Debug.LogWarning("QueueBuilder: levelData is null", this);
            return;
        }

        if (queueIndex < 0 || queueIndex >= levelData.queues.Length)
        {
            Debug.LogWarning("QueueBuilder: queueIndex out of range", this);
            return;
        }

        if (rowsRoot == null)
            rowsRoot = transform;

        // clear cũ
        for (int i = rowsRoot.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(rowsRoot.GetChild(i).gameObject);
        }

        var qData = levelData.queues[queueIndex];
        if (qData == null || qData.rows == null)
            return;

        for (int rowIdx = 0; rowIdx < qData.rows.Length; rowIdx++)
        {
            var rowData = qData.rows[rowIdx];
            if (rowData == null || rowData.count <= 0) continue;

            // tạo Row object
            GameObject rowGO = new GameObject($"Row_{rowIdx}");
            rowGO.transform.SetParent(rowsRoot);
            rowGO.transform.localPosition = new Vector3(
                0f,
                -rowIdx * rowSpacing,
                0f
            );

            // tạo các item trong row
            for (int i = 0; i < rowData.count; i++)
            {
                GameObject itemGO = Instantiate(itemPrefab, rowGO.transform);
                itemGO.transform.localPosition = new Vector3(
                    (i - (rowData.count - 1) / 2f) * itemSpacing,
                    0f,
                    0f
                );

                var item = itemGO.GetComponent<TrackItem>();
                if (item != null)
                {
                    item.color = rowData.color;
                    item.ApplyColor();
                    // Đặt rotation "nằm ngang" khi còn ở queue
                    item.transform.localRotation = Quaternion.Euler(0f, 0f, item.queueRotation);
                    if (item.rb != null)
                        item.rb.simulated = false; // chưa chạy physics khi còn trong queue
                }
            }
        }
    }
}
