using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemQueue : MonoBehaviour
{
    [Header("References")]
    public Transform rowsRoot;        // cùng rowsRoot với QueueBuilder
    public Transform spawnPoint;      // chỗ item xuất hiện (đỉnh queue)
    public Transform conveyorStart;   // StartPoint trên conveyor
    public SplineConveyor2D conveyor;

    [Header("Move settings")]
    public float moveDuration = 0.3f;
    public float sendInterval = 0.1f;  // độ trễ giữa các item trong hàng

    readonly List<List<TrackItem>> rows = new();
    bool isSending = false;

    void Start()
    {
        if (rowsRoot == null)
            rowsRoot = transform;

        // build danh sách các row từ hierarchy đã được QueueBuilder tạo
        rows.Clear();
        foreach (Transform rowTf in rowsRoot)
        {
            var itemsInRow = rowTf.GetComponentsInChildren<TrackItem>(includeInactive: false)
                                  .ToList();
            if (itemsInRow.Count > 0)
            {
                // đảm bảo tắt physics khi còn trong queue
                foreach (var it in itemsInRow)
                    if (it.rb != null) it.rb.simulated = false;

                rows.Add(itemsInRow);
            }
        }

        // sort để hàng trên cùng (y lớn) đứng đầu
        rows.Sort((a, b) =>
        {
            float ay = a[0].transform.position.y;
            float by = b[0].transform.position.y;
            return -ay.CompareTo(by);
        });
    }

    void Update()
    {
        // Tạm thời: click chuột trái bất kỳ để test queue này
        // Sau này bạn có thể đổi sang OnMouseDown / IPointerClick
        if (Input.GetMouseButtonDown(0))
        {
            TrySendTopRow();
        }
    }

    public void TrySendTopRow()
    {
        if (isSending) return;
        if (rows.Count == 0) return;       // queue hết hàng

        var topRow = rows[0];
        int count = topRow.Count;

        if (conveyor == null || !conveyor.HasFreeSlot(count))
        {
            Debug.Log("No space on track for this row!");
            // TODO: hiển thị "No Space!" + rung UI
            return;
        }

        StartCoroutine(SendRowRoutine(topRow));
    }
    IEnumerator MoveItemAndRotate(Transform tf,
                              Vector3 fromPos,
                              Vector3 toPos,
                              float fromAngleDeg,
                              float toAngleDeg)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / moveDuration;
            float lerpT = Mathf.Clamp01(t);

            // Move
            tf.position = Vector3.Lerp(fromPos, toPos, lerpT);

            // Rotate
            float angle = Mathf.LerpAngle(fromAngleDeg, toAngleDeg, lerpT);
            tf.rotation = Quaternion.Euler(0f, 0f, angle);

            yield return null;
        }

        tf.position  = toPos;
        tf.rotation  = Quaternion.Euler(0f, 0f, toAngleDeg);
    }


    IEnumerator SendRowRoutine(List<TrackItem> row)
    {
        isSending = true;
        rows.Remove(row);  // coi như đã gửi hàng đầu đi

        for (int i = 0; i < row.Count; i++)
        {
            TrackItem item = row[i];
            if (item == null) continue;

            // tách khỏi queue cho sạch
            item.transform.SetParent(null);

            // tắt physics khi đang bay
            if (item.rb != null)
                item.rb.simulated = false;

            // di chuyển item từ vị trí hiện tại → spawnPoint → StartPoint
            // 1) từ vị trí hàng → SpawnPoint: chỉ move
            yield return StartCoroutine(
                MoveItem(item.transform, item.transform.position, spawnPoint.position)
            );

            // 2) SpawnPoint → StartPoint: move + xoay từ queueRotation sang conveyorRotation
            float startAngle  = item.queueRotation;
            float targetAngle = item.conveyorRotation;

            yield return StartCoroutine(
                MoveItemAndRotate(
                    item.transform,
                    spawnPoint.position,
                    conveyorStart.position,
                    startAngle,
                    targetAngle
                )
            );


            // bật lại physics → SplineConveyor2D sẽ tự bắt và kéo item
            if (item.rb != null)
                item.rb.simulated = true;

            if (i < row.Count - 1)
                yield return new WaitForSeconds(sendInterval);
        }

        isSending = false;
    }

    IEnumerator MoveItem(Transform tf, Vector3 from, Vector3 to)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / moveDuration;
            tf.position = Vector3.Lerp(from, to, t);
            yield return null;
        }
        tf.position = to;
    }
}
