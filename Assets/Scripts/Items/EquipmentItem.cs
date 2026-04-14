public abstract class EquipmentItem : ItemBase, IEquipable
{
    public EquipmentSlot Slot { get; }

    public EquipmentItem(string id, 
                         string displayName, 
                         string nameLocalizationKey, 
                         string descLocalizationKey, 
                         ItemCategory category, 
                         int maxStackSize, 
                         int sellPrice, 
                         bool isQuestItem,
                         EquipmentSlot slot)
        : base(id, displayName, nameLocalizationKey, descLocalizationKey, category, maxStackSize, sellPrice, isQuestItem)
    {
        Slot = slot;
    }

    public EquipmentItem(EquipmentDataSO data)
        : this(data.Id,
               data.DisplayName,
               data.NameLocalizationKey,
               data.DescLocalizationKey,
               data.Category,
               data.MaxStackSize,
               data.SellPrice,
               data.IsQuestItem,
               data.Slot)
    {
    }

    public StatModifier[] GetStatModifiers()
    {
        // 장비가 제공하는 스탯 보너스를 반환하는 로직을 구현해야 합니다.
        return new StatModifier[0];
    }

    public bool CanEquip(Actor wearer)
    {
        // 착용자가 이 장비를 착용할 수 있는지 여부를 결정하는 로직을 구현해야 합니다.
        return true;
    }

    public void OnEquip(Actor wearer)
    {
        // 장비가 착용될 때 발생하는 효과를 구현해야 합니다.
    }

    public void OnUnequip(Actor wearer)
    {
        // 장비가 벗겨질 때 발생하는 효과를 구현해야 합니다.
    }

    public bool IsEquipped { get; private set; }
}
