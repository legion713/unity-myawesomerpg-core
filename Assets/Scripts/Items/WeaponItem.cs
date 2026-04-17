using System.Collections.Generic;

public class WeaponItem : EquipmentItem
{
    // 무기 아이템에 대한 추가적인 속성이나 메서드를 여기에 구현할 수 있습니다.
    private int _minDamage; // 최소 공격력을 나타내는 속성
    private int _maxDamage; // 최대 공격력을 나타내는 속성
    private float _attackRange; // 공격 범위를 나타내는 속성
    private bool _isTwoHanded; // 양손 무기 여부를 나타내는 속성
    private HashSet<WeaponTag> _weaponTags; // 무기 태그를 나타내는 속성

    public int MinDamage => _minDamage;
    public int MaxDamage => _maxDamage;
    public float AttackRange => _attackRange;
    public bool IsTwoHanded => _isTwoHanded;
    public IEnumerable<WeaponTag> WeaponTags => _weaponTags;

    public WeaponItem(string id, 
                      string displayName, 
                      string nameLocalizationKey, 
                      string descLocalizationKey, 
                      ItemCategory category, 
                      int maxStackSize, 
                      int sellPrice, 
                      bool isQuestItem,
                      EquipmentSlot slot,
                      int minDamage,
                      int maxDamage,
                      float attackRange,
                      bool isTwoHanded,
                      WeaponTag[] weaponTags)
        : base(id, displayName, nameLocalizationKey, descLocalizationKey, category, maxStackSize, sellPrice, isQuestItem, slot)
    {
        _minDamage = minDamage;
        _maxDamage = maxDamage;
        _attackRange = attackRange;
        _isTwoHanded = isTwoHanded;
        _weaponTags = new HashSet<WeaponTag>(weaponTags); // 배열을 HashSet으로 변환하여 저장
    }

    public WeaponItem(WeaponDataSO data)
        : this(data.Id,
               data.DisplayName,
               data.NameLocalizationKey,
               data.DescLocalizationKey,
               data.Category,
               data.MaxStackSize,
               data.SellPrice,
               data.IsQuestItem,
               data.Slot,
               data.MinDamage,
               data.MaxDamage,
               data.AttackRange,
               data.IsTwoHanded,
               data.WeaponTags)
    {
    }
}
