public interface IEquipable
{
    EquipmentSlot Slot { get; }
    StatModifier[] GetStatModifiers();

    bool CanEquip(Actor wearer);

    void OnEquip(Actor wearer);
    void OnUnequip(Actor wearer);

    bool IsEquipped { get; }
}
