using UnityEngine;

public class ActorDataSO : ScriptableObject
{
    public string DisplayName { get; set; }
    public Position Position { get; set; }

    // 주 스탯
    public int Force;
    public int Agility;
    public int Intelligence;
    public int Will;
    public int Influence;
}
