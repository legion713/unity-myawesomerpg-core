using System.Collections;
using UnityEngine;

public class KnockbackComponent : MonoBehaviour, IKnockbackable
{
    [Header("Knockback Settings")]
    [SerializeField, Range(0f, 1f)] private float knockbackResistance = 0.5f;
    [SerializeField] private float maxSpeed = 15f;
    [SerializeField] private float minSpeed = 2f;
    [SerializeField] private float longDistanceThreshold = 3f;
    [SerializeField] private LayerMask obstacleLayerMask;

    public float KnockbackResistance => knockbackResistance;
    public bool IsKnockbacking { get; private set; }

    private Coroutine knockbackCoroutine;
    private Collider2D ownCollider;

    private void Awake()
    {
        ownCollider = GetComponent<Collider2D>();
        if (obstacleLayerMask == 0)
        {
            obstacleLayerMask = LayerMask.GetMask("Wall", "Obstacles");
        }
    }

    public void ExecuteKnockback(Vector2 direction, float distance)
    {
        float adjustedDistance = CalculateKnockbackDistance(direction, distance);
        if (adjustedDistance <= 0f)
        {
            StopKnockback();
            return;
        }

        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
        }

        knockbackCoroutine = StartCoroutine(KnockbackRoutine(direction.normalized, adjustedDistance));
    }

    public void StopKnockback()
    {
        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
            knockbackCoroutine = null;
        }

        IsKnockbacking = false;
    }

    private IEnumerator KnockbackRoutine(Vector2 direction, float intendedDistance)
    {
        IsKnockbacking = true;
        float remainingDistance = intendedDistance;
        bool isShortDistance = remainingDistance < longDistanceThreshold;

        while (remainingDistance > 0.01f)
        {
            float t = remainingDistance / intendedDistance;
            float currentSpeed = isShortDistance
                ? maxSpeed * Mathf.Pow(t, 3f)
                : maxSpeed * Mathf.Sqrt(t);

            currentSpeed = Mathf.Max(currentSpeed, minSpeed);

            float moveStep = currentSpeed * Time.deltaTime;
            moveStep = Mathf.Min(moveStep, remainingDistance);

            transform.position += (Vector3)(direction * moveStep);
            remainingDistance -= moveStep;

            yield return null;
        }

        IsKnockbacking = false;
        knockbackCoroutine = null;
    }

    private void OnDisable()
    {
        StopKnockback();
    }

    float CalculateKnockbackDistance(Vector2 pushDir, float distance)
    {
        float result = Mathf.Max(0f, distance * (1f - knockbackResistance));
        if (result <= 0f || pushDir.sqrMagnitude <= 0f)
        {
            return 0f;
        }

        Vector2 normalizedDir = pushDir.normalized;

        if (ownCollider != null)
        {
            ContactFilter2D filter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = obstacleLayerMask,
                useTriggers = false
            };

            RaycastHit2D[] hits = new RaycastHit2D[8];
            int hitCount = ownCollider.Cast(normalizedDir, filter, hits, result);
            if (hitCount > 0)
            {
                float nearestHitDistance = result;
                for (int i = 0; i < hitCount; i++)
                {
                    nearestHitDistance = Mathf.Min(nearestHitDistance, hits[i].distance);
                }

                result = Mathf.Max(0f, nearestHitDistance);
                Debug.Log($"Obstacle detected at distance: {result}, Adjusting knockback distance.");
            }
        }
        else
        {
            // 콜라이더가 없으면 fallback으로 CircleCast를 사용합니다.
            float fallbackRadius = 0.5f;
            RaycastHit2D hit = Physics2D.CircleCast(transform.position, fallbackRadius, normalizedDir, result, obstacleLayerMask);
            if (hit.collider != null)
            {
                result = Mathf.Max(0f, hit.distance);
                Debug.Log($"Obstacle detected at distance: {result}, Adjusting knockback distance.");
            }
        }

        return result;
    }

    void OnDrawGizmos()
    {
        // 컴포넌트 유닛의 앞(탑다운 시점)과 뒤를 시각화하는 Gizmos를 그립니다.
        Gizmos.color = Color.tomato;
        Gizmos.DrawLine(transform.position, transform.position + transform.up * 1f); // 앞 방향을 빨간 선으로 시각화
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position - transform.up * 1f); // 뒤 방향을 파란 선으로 시각화
    }
}
