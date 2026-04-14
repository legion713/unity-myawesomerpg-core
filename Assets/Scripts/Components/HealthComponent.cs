public class HealthComponent : IComponent
{
    private Actor owner; // 이 컴포넌트가 붙어있는 Actor를 참조할 수 있도록 합니다.
    private StatsComponent _statsComponent; // HealthComponent가 StatsComponent에 접근할 수 있도록 참조를 저장합니다.
    private bool _deathHandled;

    public int MaxHealth { get; set; } // 최대 체력, 나중에는 별도의 클래스 (예: HealthStats)로 분리할 수도 있어.
    public int CurrentHealth { get; set; }
    public event System.Action<Actor> Died; // Actor가 죽었을 때 호출되는 이벤트입니다. 구독자들은 이 이벤트를 통해 Actor가 죽었음을 알 수 있습니다.

    public void OnAttach(Actor owner)
    {
        // Actor에 컴포넌트가 붙을 때 초기화 작업이 필요하면 여기서 하면 돼.
        this.owner = owner; // 컴포넌트가 붙은 Actor를 참조할 수 있도록 저장해둡니다.
        _deathHandled = false;
        if (owner.TryGetComponent<StatsComponent>(out var statsComponent))
        {
            _statsComponent = statsComponent; // StatsComponent 참조를 저장합니다.
        }
        else
        {
            // StatsComponent가 없으면 기본값으로 초기화하거나, 예외를 던질 수도 있습니다.
            MaxHealth = 999; // 기본 최대 체력 설정
            CurrentHealth = MaxHealth; // 현재 체력을 최대 체력으로 초기화
            return;
        }
        this.MaxHealth = _statsComponent.Get(StatType.MaxHP).Value; // StatsComponent에서 "Health" 스탯의 값을 최대 체력으로 설정합니다.
        this.CurrentHealth = MaxHealth; // 현재 체력을 최대 체력으로 초기화합니다.
    }

    public void OnDetach()
    {
        // Actor에서 컴포넌트가 떨어질 때 정리 작업이 필요하면 여기서 하면 돼.
        this.owner = null; // 참조를 해제하여 메모리 누수를 방지합니다.
        this._statsComponent = null; // StatsComponent 참조도 해제합니다.
        _deathHandled = false;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || owner == null || _deathHandled)
        {
            return;
        }

        CurrentHealth -= damage;
        if (CurrentHealth < 0) CurrentHealth = 0;

        if (CurrentHealth == 0)
        {
            HandleDeath();
        }

        // Debug.Log($"Took {damage} damage. Current health: {CurrentHealth}/{MaxHealth}");
    }

    private void HandleDeath()
    {
        if (_deathHandled)
        {
            return;
        }

        _deathHandled = true;
        owner.MarkAsDead();
        Died?.Invoke(owner);
    }
}
