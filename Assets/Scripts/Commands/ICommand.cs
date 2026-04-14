public interface ICommand
{
    // 커맨드 패턴에서 실행될 행동을 정의하는 인터페이스입니다. 이 인터페이스를 구현하는 클래스는 Execute 메서드를 통해 특정 행동을 수행할 수 있습니다.
    void Execute();
}
