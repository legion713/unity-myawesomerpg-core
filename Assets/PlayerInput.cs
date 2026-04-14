using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [Header("Debug")]
    [SerializeField] private bool enableInputDebug = true;
    [SerializeField] private bool verboseDragLog = false;
    [SerializeField] private Color debugLineColor = Color.yellow;
    [SerializeField] private float dragLogInterval = 0.15f;

    private ISlingable slingable;
    private Camera mainCamera;
    private bool isDragging;
    private Vector2 dragStartWorldPos;
    private float nextDragLogTime;

    private void Awake()
    {
        slingable = GetComponent<ISlingable>();
        mainCamera = Camera.main;

        if (slingable == null)
        {
            Debug.LogError("PlayerInput requires a component that implements ISlingable on the same GameObject.");
            enabled = false;
        }

        if (mainCamera == null)
        {
            Debug.LogError("No Main Camera found. Tag your camera as MainCamera.");
            enabled = false;
        }
    }

    private void OnMouseDown()
    {
        if (!slingable.CanSling)
        {
            if (enableInputDebug)
            {
                Debug.Log($"[{name}] OnMouseDown ignored | CanSling is false");
            }

            return;
        }

        isDragging = true;
        dragStartWorldPos = GetMouseWorldPosition();
        slingable.BeginDrag(dragStartWorldPos);

        if (enableInputDebug)
        {
            Debug.Log($"[{name}] OnMouseDown | start={dragStartWorldPos}");
        }
    }

    private void OnMouseDrag()
    {
        if (!isDragging)
        {
            return;
        }

        Vector2 currentMouseWorldPos = GetMouseWorldPosition();
        slingable.UpdateDrag(currentMouseWorldPos);
        Debug.DrawLine(dragStartWorldPos, currentMouseWorldPos, debugLineColor);

        if (enableInputDebug && verboseDragLog && Time.time >= nextDragLogTime)
        {
            float dragDistance = Vector2.Distance(dragStartWorldPos, currentMouseWorldPos);
            Debug.Log($"[{name}] OnMouseDrag | current={currentMouseWorldPos} | distance={dragDistance:F3}");
            nextDragLogTime = Time.time + dragLogInterval;
        }
    }

    private void OnMouseUp()
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;

        Vector2 dragEndWorldPos = GetMouseWorldPosition();
        SlingReleaseData releaseData = new SlingReleaseData(
            dragStartWorldPos,
            dragEndWorldPos,
            slingable.MaxDragDistance);

        slingable.Release(releaseData);

        if (enableInputDebug)
        {
            Vector2 launchForce = -releaseData.ClampedDragVector * slingable.ForceMultiplier;
            Debug.Log($"[{name}] OnMouseUp | end={dragEndWorldPos} | drag={releaseData.DragVector.magnitude:F3} | clamped={releaseData.ClampedDragVector.magnitude:F3} | launchForce={launchForce}");
        }
    }

    private void OnDisable()
    {
        if (isDragging && slingable != null)
        {
            slingable.CancelDrag();
            isDragging = false;
        }
    }

    private Vector2 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        Vector3 world = mainCamera.ScreenToWorldPoint(mousePos);
        return new Vector2(world.x, world.y);
    }
}
