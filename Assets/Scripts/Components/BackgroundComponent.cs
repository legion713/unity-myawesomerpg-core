public class BackgroundComponent : IComponent
{
    private Actor _actor;
    // 플레이어 및 일부 NPC의 배경 이야기를 관리하는 컴포넌트입니다. D&D나 Pathfinder 시리즈의 클래스 같은 역할을 합니다.
    // 1. 기본 HP
    // 2. 기본 SP
    // 3. 고유 Feature (예: Fighter의 Second Wind, Rogue의 Sneak Attack 등)
    // 4. Primary Ability Score Bonus (예: Fighter는 Force, Rogue는 Agility 등)
    // 5. 기타 배경에 따른 보너스 (예: 특정 상황에서의 공격력 보너스, 특정 스킬에 대한 보너스 등)
    // 6. 시작 숙련 장비 (예: Fighter는 갑옷과 무기, Rogue는 가벼운 갑옷과 단검 등)
    // 7. 배경 스토리 (예: 캐릭터의 과거, 성격, 목표 등)
    // 배경 컴포넌트는 캐릭터의 정체성과 플레이 스타일을 형성하는 중요한 요소입니다. 게임 내에서 캐릭터가 어떤 역할을 수행할지, 어떤 상황에서 강점을 발휘할지 등을 결정하는 데 큰 영향을 미칩니다.
    // 또한, 배경 컴포넌트는 캐릭터의 성장과 발전에도 영향을 줄 수 있습니다. 예를 들어, 특정 배경을 선택하면 레벨업 시 특정 스탯에 더 많은 포인트를 투자할 수 있거나, 특정 스킬에 대한 보너스를 받을 수 있습니다. 이를 통해 플레이어는 자신의 캐릭터를 더욱 개성 있게 만들 수 있습니다.

    private string _name; // 배경의 이름 (예: "Fighter", "Rogue", "Mage" 등)
    private string _description; // 배경에 대한 설명

    private int _baseHP; // 배경이 제공하는 기본 HP 보너스
    private int _baseSP; // 배경이 제공하는 기본 SP 보너스


    public void OnAttach(Actor owner)
    {
        // Actor에 컴포넌트가 붙을 때 초기화 작업이 필요하면 여기서 하면 돼.
        _actor = owner; // 컴포넌트가 붙은 Actor를 참조할 수 있도록 저장해둡니다.
    }

    public void OnDetach()
    {
        // Actor에서 컴포넌트가 떨어질 때 정리 작업이 필요하면 여기서 하면 돼.
        _actor = null; // 참조를 해제하여 메모리 누수를 방지합니다.
    }
}
