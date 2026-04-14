public class MoveCommand : ICommand
{
    private readonly Actor actor;
    private readonly GridPosition direction;

    public MoveCommand(Actor actor, GridPosition direction)
    {
        this.actor = actor;
        this.direction = direction;
    }

    public void Execute()
    {
        if (actor.TryGetComponent<MovableComponent>(out var movable) && movable.IsMovable)
        {
            // 이동 로직을 구현합니다. 예: Actor의 위치를 direction에 따라 변경
            actor.Position = actor.Position + direction;
            // Debug.Log($"Actor moved to new position: {actor.Position.X}, {actor.Position.Y}");
        }
        else
        {
            return;
            // Debug.Log("Actor cannot move.");
        }
    }
}
