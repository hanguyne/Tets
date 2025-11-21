using System.Collections;
using UnityEngine;

public class TargetGate2D : MonoBehaviour
{
    [Header("Gate")]
    public float pullSpeed = 5f;
    public float stopDistance = 0.05f;
    public bool captureMultiple = false;

    bool isCapturing = false;

    // CaptureZone sẽ gọi hàm này
    public void StartCapture(BoxMoveToConveyor mover, Rigidbody2D rb)
    {
        if (!captureMultiple && isCapturing) return;
        StartCoroutine(CaptureRoutine(mover, rb));
    }

    IEnumerator CaptureRoutine(BoxMoveToConveyor mover, Rigidbody2D rb)
    {
        isCapturing = true;

        // Gate giành quyền điều khiển
        mover.CaptureByGate();
        rb.linearVelocity  = Vector2.zero;
        rb.simulated = false;          // tắt physics, tự kéo transform

        Vector3 target = transform.position; // tâm Gate (vòng tròn to)

        while ((rb.transform.position - target).sqrMagnitude > stopDistance * stopDistance)
        {
            rb.transform.position = Vector3.MoveTowards(
                rb.transform.position,
                target,
                pullSpeed * Time.deltaTime
            );
            yield return null;
        }

        rb.transform.position = target;
        yield return null;

        Destroy(rb.gameObject);        // tới gate thì biến mất

        isCapturing = false;
    }
}
