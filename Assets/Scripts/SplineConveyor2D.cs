using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

[RequireComponent(typeof(SplineContainer))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class SplineConveyor2D : MonoBehaviour
{
    [Header("Movement")]
    public float baseSpeed = 2f;
    public bool reverse = false;

    [Tooltip("Khoảng cách từ spline để bắt đầu kéo item")]
    public float captureRadius = 0.3f;

    [Tooltip("Lerp velocity cho đỡ gắt")]
    public float accelSmooth = 15f;

    [Header("Capacity (số item đơn lẻ trên track)")]
    public int maxItemsOnTrack = 40;   // thay đổi theo level

    SplineContainer spline;

    // các item đang ở trên băng chuyền
    readonly List<TrackItem> items = new();

    public int CurrentCount => items.Count;
    public float FillPercent => maxItemsOnTrack <= 0 ? 0f : (float)CurrentCount / maxItemsOnTrack;

    void Awake()
    {
        spline = GetComponent<SplineContainer>();
    }

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;

        var rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    /// Kiểm tra có đủ chỗ cho 'incomingCount' item nữa không
    public bool HasFreeSlot(int incomingCount = 1)
    {
        return CurrentCount + incomingCount <= maxItemsOnTrack;
    }

    // Item bước vào vùng track
    void OnTriggerEnter2D(Collider2D other)
    {
        var item = other.GetComponent<TrackItem>();
        if (item == null) return;

        if (!items.Contains(item))
            items.Add(item);
    }

    // Item rời khỏi vùng track (nếu có)
    void OnTriggerExit2D(Collider2D other)
    {
        var item = other.GetComponent<TrackItem>();
        if (item == null) return;

        items.Remove(item);
    }

    void FixedUpdate()
{
    if (spline == null || items.Count == 0)
        return;

    float speed = baseSpeed;

    foreach (var item in items)
    {
        if (item == null) continue;

        var rb = item.rb;
        if (rb == null) continue;

        Vector2 worldPos = rb.position;
        Vector3 localPos = transform.InverseTransformPoint(worldPos);

        // 1) tìm điểm gần nhất + t
        float3 nearest;
        float t;
        SplineUtility.GetNearestPoint(
            spline.Spline,
            (float3)localPos,
            out nearest,
            out t,
            resolution: 8,
            iterations: 2
        );

        Vector2 worldNearest = transform.TransformPoint((Vector3)nearest);
        float dist = Vector2.Distance(worldPos, worldNearest);

        // còn xa spline thì chưa bắt lên
        if (dist > captureRadius)
            continue;

        // 2) snap vị trí lên spline
        rb.position = worldNearest;

        // 3) lấy tiếp tuyến
        float3 localTan = SplineUtility.EvaluateTangent(spline.Spline, t);
        Vector2 worldTan = transform.TransformDirection((Vector3)localTan);
        if (worldTan.sqrMagnitude < 0.0001f)
            continue;

        if (reverse)
            worldTan = -worldTan;

        Vector2 dir2D = worldTan.normalized;

        // 4) set velocity dọc tiếp tuyến
        Vector2 targetVel = dir2D * speed;
        rb.linearVelocity = Vector2.Lerp(
            rb.linearVelocity,
            targetVel,
            accelSmooth * Time.fixedDeltaTime
        );

        // 5) XOAY THEO TIẾP TUYẾN
        // 1) góc mục tiêu “thô” theo tiếp tuyến
        float rawTargetAngle = Mathf.Atan2(dir2D.y, dir2D.x) * Mathf.Rad2Deg
                            + item.rotationOffsetDeg;

        float currentAngle = rb.rotation;

        // 2) Vì item đối xứng 180°, ta chọn giữa góc này và góc +180° cái nào gần hơn
        float optionA = rawTargetAngle;
        float optionB = rawTargetAngle + 180f;

        // sai khác giữa currentAngle với từng option (đã chuẩn hóa [-180,180])
        float diffA = Mathf.Abs(Mathf.DeltaAngle(currentAngle, optionA));
        float diffB = Mathf.Abs(Mathf.DeltaAngle(currentAngle, optionB));

        // nếu quay sang optionB ít “xoay” hơn thì dùng optionB
        float targetAngle = diffB < diffA ? optionB : optionA;

        // 3) Lerp như cũ
        float newAngle = Mathf.LerpAngle(
            currentAngle,
            targetAngle,
            accelSmooth * Time.fixedDeltaTime
        );

        rb.MoveRotation(newAngle);

    }
}


#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        UnityEditor.Handles.color = Color.yellow;
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 0.5f,
            $"OnTrack: {CurrentCount}/{maxItemsOnTrack} ({FillPercent:P0})"
        );
    }
#endif
}
