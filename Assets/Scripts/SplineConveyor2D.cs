using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;

[RequireComponent(typeof(SplineContainer))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class SplineConveyor2D : MonoBehaviour
{
    [Header("Spline Conveyor")]
    public float speed = 2f;
    public bool reverse = false;

    [Tooltip("Khoảng cách từ spline để bắt đầu kéo (độ dày mặt băng)")]
    public float captureRadius = 0.3f;

    [Tooltip("Lerp velocity cho đỡ gắt")]
    public float accelSmooth = 15f;

    SplineContainer spline;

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

    void OnTriggerStay2D(Collider2D other)
    {
        if (spline == null) return;

        var rb = other.attachedRigidbody;
        if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic) return;
        
        // NEW: nếu Box đang bị gate giữ thì không kéo nữa
        var mover = other.GetComponent<BoxMoveToConveyor>();
        if (mover != null && mover.CapturedByGate)
            return;

        // vị trí hiện tại của box (world)
        Vector2 worldPos = rb.position;
        Vector3 localPos = transform.InverseTransformPoint(worldPos);

        // tìm điểm gần nhất trên spline (local) + t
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

        // đổi sang world để đo khoảng cách
        Vector2 worldNearest = transform.TransformPoint((Vector3)nearest);
        float dist = Vector2.Distance(worldPos, worldNearest);

        // còn xa spline -> chưa cho lên băng chuyền
        if (dist > captureRadius)
            return;

        // SNAP thẳng box lên spline (đây là chỗ "đặt lên trên conveyor")
        rb.position = worldNearest;

        // nói cho Box biết là đã lên băng chuyền, dừng tự điều khiển
        if (mover != null)
        {
            mover.SnapToConveyor();
        }

        // lấy tiếp tuyến tại t
        float3 localTan = SplineUtility.EvaluateTangent(spline.Spline, t);
        Vector2 worldTan = transform.TransformDirection((Vector3)localTan);

        if (worldTan.sqrMagnitude < 0.0001f)
            return;

        if (reverse)
            worldTan = -worldTan;

        Vector2 dir2D = worldTan.normalized;
        Vector2 targetVel = dir2D * speed;

        // Lerp nhẹ velocity cho mượt
        rb.linearVelocity = Vector2.Lerp(
            rb.linearVelocity,
            targetVel,
            accelSmooth * Time.fixedDeltaTime
        );
    }
}
