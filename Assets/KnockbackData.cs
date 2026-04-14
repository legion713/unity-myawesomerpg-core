using UnityEngine;

public struct KnockbackData
{
    // 넉백 헤더
    [Header("Knockback Settings")]
    public Vector2 Direction; // 넉백 방향.
    public float Distance; // 넉백 거리.
    public float Duration; // 넉백 지속 시간.(예: 0.5초, 애니메이션, 효과 지속 시간과 일치하도록 설정)
    // 넉백을 발생시킨 원천에 대한 참조(예: 공격자, 스킬 이펙트 등), 필요에 따라 추가적인 정보(예: 공격력, 기술 레벨 등)를 포함할 수 있습니다.
    public GameObject source; // 넉백을 발생시킨 원천(예: 공격자, 스킬 이펙트 등)
    // 주입 받는 필드
    public int SlingStrength; // 슬링 강도, 필요에 따라 추가적인 정보(예: 공격력, 기술 레벨 등)를 포함할 수 있습니다.

    public KnockbackData(Vector2 direction, float distance, float duration, GameObject source, int slingStrength)
    {
        Direction = direction;
        Distance = distance;
        Duration = duration;
        this.source = source;
        SlingStrength = slingStrength;
    }
}
