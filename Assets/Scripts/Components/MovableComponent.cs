public class MovableComponent : IComponent
{
    private Actor owner; // 이 컴포넌트가 붙어있는 Actor를 참조할 수 있도록 합니다.
    public float Speed { get; set; }
    public bool IsMovable { get; set; } = true;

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
}
