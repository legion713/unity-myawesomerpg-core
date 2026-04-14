public interface IComponent
{
    // Marker interface for components
    void OnAttach(Actor owner);
    void OnDetach(); // 이걸 쓸 일이 있을까? 흠...
}