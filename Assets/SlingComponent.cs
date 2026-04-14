using UnityEngine;

public class SlingComponent : MonoBehaviour, ISlingable
{
    [Header("Launch Settings")]
    [SerializeField] private float forceMultiplier = 12f;
    [SerializeField] private float maxDragDistance = 3f;
    [SerializeField] private bool canSling = true;

    private Rigidbody2D rb;

    public bool CanSling => canSling;
    public float MaxDragDistance => maxDragDistance;
    public float ForceMultiplier => forceMultiplier;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("SlingComponent requires Rigidbody2D on the same GameObject.");
            enabled = false;
        }
    }

    public void BeginDrag(Vector2 startWorldPosition)
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    public void UpdateDrag(Vector2 currentWorldPosition)
    {
        // Reserved for aim/preview visualization or animation hooks.
    }

    public void Release(SlingReleaseData releaseData)
    {
        // Pull direction is opposite of launch direction, like a marble flick/slingshot.
        Vector2 launchForce = -releaseData.ClampedDragVector * forceMultiplier;
        rb.AddForce(launchForce, ForceMode2D.Impulse);
    }

    public void CancelDrag()
    {
        // Reserved for cancel animation/effects.
    }

    public void SetCanSling(bool value)
    {
        canSling = value;
    }

    [System.Obsolete]
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.TryGetComponent<IKnockbackable>(out var knockbackable))
        {
            var _pushDir = collision.GetContact(0).point - (Vector2)transform.position;
            knockbackable.ExecuteKnockback(_pushDir.normalized, 5f); // 예시로 2f의 거리로 넉백을 실행, 실제로는 기술 데이터에 명시된 계산 로직을 사용해야 합니다.
        }
        
        return;
    }
}
