using UnityEngine;

public interface ISlingable
{
	bool CanSling { get; }
	float MaxDragDistance { get; }
	float ForceMultiplier { get; }

	void BeginDrag(Vector2 startWorldPosition);
	void UpdateDrag(Vector2 currentWorldPosition);
	void Release(SlingReleaseData releaseData);
	void CancelDrag();
}

public readonly struct SlingReleaseData
{
	public readonly Vector2 DragStartWorldPosition;
	public readonly Vector2 DragEndWorldPosition;
	public readonly Vector2 DragVector;
	public readonly Vector2 ClampedDragVector;

	public SlingReleaseData(
		Vector2 dragStartWorldPosition,
		Vector2 dragEndWorldPosition,
		float maxDragDistance)
	{
		DragStartWorldPosition = dragStartWorldPosition;
		DragEndWorldPosition = dragEndWorldPosition;
		DragVector = dragEndWorldPosition - dragStartWorldPosition;
		ClampedDragVector = Vector2.ClampMagnitude(DragVector, maxDragDistance);
	}
}
