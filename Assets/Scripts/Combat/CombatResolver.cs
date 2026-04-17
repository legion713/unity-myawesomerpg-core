public static class CombatResolver
{
    // 이 클래스는 전투 관련 계산을 담당하는 유틸리티 클래스입니다.
    // 예를 들어, 피해 계산, 명중 계산, 치명타 계산 등을 이곳에서 처리할 수 있습니다.

    public static int CalculateDamage(Actor attacker, Actor defender)
    {
        // 공격자와 방어자의 스탯을 가져옵니다.
        StatsComponent attackerStats = attacker.GetComponent<StatsComponent>();
        StatsComponent defenderStats = defender.GetComponent<StatsComponent>();

        // // 공격력과 피해 감소량을 계산합니다.
        // int attackDamage = attackerStats.Get(StatType.Damage);
        // int damageReduction = defenderStats.Get(StatType.DamageReduction);

        // // 최종 피해량을 계산합니다. (간단한 공식으로 예시를 들면)
        // int finalDamage = Mathf.Max(0, attackDamage - damageReduction);

        // // 추가로 명중 계산, 치명타 계산 등을 여기에 넣을 수 있습니다.

        // return finalDamage;

        return 0; // 임시로 0을 반환합니다. 실제 계산 로직은 위의 주석된 부분을 참고하여 구현해야 합니다.
    }
}