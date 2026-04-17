using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TestScript : MonoBehaviour
{
    // 이 스크립트는 summary 주석을 보려고 만든 테스트용 스크립트야. Actor 클래스의 메서드들을 호출해서 summary 주석이 잘 보이는지 확인해보자.
    // ActorController 처럼 써볼...까?
    public string Identity => "GOD"; // 이건 그냥 예시로 넣어본 거야. 나중에 필요하면 지워도 돼.
    private Actor actor; // 아직 빈 Actor 객체를 생성해두자. Start()에서 초기화할 거야.
    private ActorFactory actorFactory; // ActorFactory도 만들어보자. Start()에서 초기화할 거야.
    private TestItemFactory itemFactory; // TestItemFactory도 만들어보자. Start()에서 초기화할 거야.

    void Start()
    {
        itemFactory = new TestItemFactory();
        actorFactory = new ActorFactory();
        actor = actorFactory.CreateActor();
        // Actor에서 컴포넌트를 가져와보자.
        if (actor.TryGetComponent<HealthComponent>(out var retrievedHealth))
        {
            Debug.Log($"Retrieved Health Component: {retrievedHealth.CurrentHealth}/{retrievedHealth.MaxHealth}");
        }
        else
        {
            Debug.Log("Health Component not found.");
        }
    }

    void Update()
    {
        // 매 프레임마다 Actor의 HealthComponent에 데미지를 입혀보자.
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            DealDamage(5); // 스페이스 키를 누르면 5의 데미지를 입히는 메서드를 호출해보자.
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            CheckDictionary();
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            AddModifier();
            // actor.TryGetComponent<StatsComponent>(out var stats);
            // actor.TryGetComponent<HealthComponent>(out var health);
            // var number = stats.Get(StatType.MaxHP).Value;
            // var maxHP = health.MaxHealth;
            // Debug.Log($"MaxHP value: {number}");
            // Debug.Log($"MaxHealth value: {maxHP}");
            // 두 개의 스탯이 연동이 되는지 확인.
            DisplayActorStats();
        }

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            AddDamageBonusModifier();
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            EquipItem();
        }

        if (Keyboard.current.uKey.wasPressedThisFrame)
        {
            UnequipItem();
        }
    }
    
    public void AddModifier()
    {
        if (actor.TryGetComponent<StatsComponent>(out var stats))
        {
            var modifier = new StatModifier(5, ModifierType.Flat, this); // 예시로 힘(Force) 스탯에 플랫 타입의 모디파이어를 추가해보자. 값은 5로 설정할게.;
            stats.Get(StatType.Force).AddModifier(modifier);
            Debug.Log($"Added modifier to Force stat. New value: {stats.Get(StatType.Force).Value}");
        }
    }

    public void AddDamageBonusModifier()
    {
        if (actor.TryGetComponent<StatsComponent>(out var stats))
        {
            var modifier = new StatModifier(10, ModifierType.Percent, this); // 예시로 데미지 보너스(DamageBonus) 스탯에 퍼센트 타입의 모디파이어를 추가해보자. 값은 10%로 설정할게.
            stats.Get(StatType.DamageBonus).AddModifier(modifier);
            Debug.Log($"Added modifier to DamageBonus stat. New value: {stats.Get(StatType.DamageBonus).Value}");
        }
    }

    public void DisplayActorStats()
    {
        // 어... Force와 DamageBonus 스탯이 연동이 되는지 확인해보자.
        if (actor.TryGetComponent<StatsComponent>(out var stats))
        {
            var forceValue = stats.Get(StatType.Force).Value;
            var damageBonusValue = stats.Get(StatType.DamageBonus).Value;
            Debug.Log($"Force: {forceValue}, DamageBonus: {damageBonusValue}");
        }
    }
    public void DealDamage(int damage)
    {
        if (actor.IsDead)
        {
            Debug.Log("Actor is already dead. Cannot deal more damage.");
            return;
        }
        if (actor.TryGetComponent<HealthComponent>(out var health))
        {
            
            health.TakeDamage(damage);
            Debug.Log($"Dealt {damage} damage. Current health: {health.CurrentHealth}/{health.MaxHealth}");
        }
    }

    public void CheckDictionary()
    {
        // 디버그로 현재 딕셔너리 뭐 들어있는지 찍어보자.
        var dictionaryList = actor.GetDictionaryList();
        Debug.Log("Current components in the actor:");
        foreach (var component in dictionaryList)
        {
            Debug.Log($" - {component}");
        }
    }

    public void EquipItem()
    {
        var weapon = itemFactory.CreateItem();
        if (actor.TryGetComponent<EquipmentComponent>(out var equipment))
        {
            equipment.Equip(weapon);
            Debug.Log($"Equipped item: {weapon.DisplayName}");
        }
    }

    public void UnequipItem()
    {
        if (actor.TryGetComponent<EquipmentComponent>(out var equipment))
        {
            Debug.Log($"Unequipped item: {equipment.GetInfo(EquipmentSlot.MainHand)}");
            equipment.Unequip(EquipmentSlot.MainHand); // 예시로 메인 핸드 슬롯의 아이템을 벗겨보자.
        }
    }
}
