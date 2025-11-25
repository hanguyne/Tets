using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class TrackItem : MonoBehaviour
{
    public enum ItemColor { Red, Green, Blue, Yellow }

    public ItemColor color;
    public float rotationOffsetDeg = 0f;
    public float queueRotation   = -180f; // trạng thái khi ở queue (nằm ngang)
    public float conveyorRotation = -90f;  // trạng thái khi nằm trên conveyor


    [HideInInspector] public Rigidbody2D rb;
    SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        ApplyColor();
    }

    // gọi hàm này bất cứ khi nào bạn đổi 'color'
    public void ApplyColor()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();

        Color c = Color.white;
        switch (color)
        {
            case ItemColor.Red:    c = new Color(0.95f, 0.25f, 0.25f); break;
            case ItemColor.Green:  c = new Color(0.3f, 0.9f, 0.4f);   break;
            case ItemColor.Blue:   c = new Color(0.3f, 0.6f, 1.0f);   break;
            case ItemColor.Yellow: c = new Color(1.0f, 0.9f, 0.3f);   break;
        }

        sr.color = c;
    }

#if UNITY_EDITOR
    // Để khi đổi màu trong Inspector lúc edit cũng cập nhật ngay
    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            ApplyColor();
        }
    }
#endif
}
