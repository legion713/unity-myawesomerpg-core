using UnityEngine;

public class ActorFactory
{
    // 진짜 Factory는 아니고 Test용 스크립트입니다. Actor 클래스의 메서드들을 호출해서 summary 주석이 잘 보이는지 확인해보자.
    public Actor CreateActor()
    {
            var actor = new Actor { DisplayName = "Test Actor", Position = new Position(0f, 0f) };
            Debug.Log($"Created Actor with ID: {actor.Id} and DisplayName: {actor.DisplayName}");

            // 1. StatsComponent 추가
            var statsComponent = new StatsComponent(20,20,20,20,20); // 기본 생성자로 인해 주 스탯이 모두 10으로 초기화됩니다.
            actor.AddComponent(statsComponent);

            // 2. HealthComponent 추가
            var healthComponent = new HealthComponent();
            actor.AddComponent(healthComponent);

            // 3. MovableComponent 추가
            var movableComponent = new MovableComponent { Speed = 5f };
            actor.AddComponent(movableComponent);

            // 4. ActableComponent 추가
            var actableComponent = new ActableComponent();
            actor.AddComponent(actableComponent);

            // 5. PushableComponent 추가
            var pushableComponent = new PushableComponent();
            actor.AddComponent(pushableComponent);

            // 6. EquipmentComponent 추가
            var equipmentComponent = new EquipmentComponent();
            actor.AddComponent(equipmentComponent);

            Debug.Log("조립 완료!");

            return actor;
    }
}
