using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GateCaptureZone : MonoBehaviour
{
    [Tooltip("Kéo Gate (root) vào đây")]
    public TargetGate2D gate;

    void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true; // đây là vùng tóm
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (gate == null) return;

        var mover = other.GetComponent<BoxMoveToConveyor>();
        var rb    = other.attachedRigidbody;
        if (mover == null || rb == null) return;

        gate.StartCapture(mover, rb);
    }
}
