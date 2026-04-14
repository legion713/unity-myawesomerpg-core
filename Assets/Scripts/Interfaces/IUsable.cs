using UnityEngine;

public interface IUsable
{
    bool CanUse(Actor user);
    void Use(Actor user);
}
