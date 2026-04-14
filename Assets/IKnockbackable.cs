using UnityEngine;

public interface IKnockbackable
{
    float KnockbackResistance { get; }
    bool IsKnockbacking { get; }
    void ExecuteKnockback(Vector2 direction, float distance);
    void StopKnockback();
}
