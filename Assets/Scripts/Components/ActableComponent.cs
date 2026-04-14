
public class ActableComponent : IComponent
{
    private Actor owner; // 이 컴포넌트가 붙어있는 Actor를 참조할 수 있도록 합니다.
    public void OnAttach(Actor actor)
    {
        // 컴포넌트가 액터에 부착될 때 호출되는 메서드입니다.
        this.owner = actor;
    }
    public void OnDetach()
    {
        // 컴포넌트가 액터에서 제거될 때 호출되는 메서드입니다.
        this.owner = null;
    }

    public void Act()
    {
        // 이 메서드는 Actor가 행동을 할 때 호출됩니다. 예를 들어, 턴제 게임에서 Actor가 자신의 턴에 행동을 할 때 이 메서드를 호출할 수 있습니다.
        // 여기서 행동 로직을 구현하면 됩니다. 예: 이동, 공격, 스킬 사용 등.
    }

    public void TestAct(Actor target)
    {
        // Push 호출해보기
        if (target.TryGetComponent<PushableComponent>(out var pushable))
        {
            pushable.Push(new GridPosition(1, 0)); // 예시로 오른쪽으로 밀기
        }
    }
}
