using System.Collections.Generic;
public class EquipmentComponent : IComponent
{
    private Actor _owner;

    private Dictionary<EquipmentSlot, IEquipable> _equippedItems; // 나중에 장비 슬롯과 장비 아이템을 관리하기 위한 딕셔너리를 추가할 수 있습니다.
    public void OnAttach(Actor owner)
    {
        _owner = owner;
        _equippedItems = new Dictionary<EquipmentSlot, IEquipable>();
        // Implementation for when the component is attached
    }

    public void OnDetach()
    {
        _owner = null;
        _equippedItems.Clear();
        // Implementation for when the component is detached
    }

    public string GetInfo(EquipmentSlot slot)
    {
        // Implementation for getting information about the equipment component
        if (_equippedItems.TryGetValue(slot, out var equipment))
        {
            if (equipment is ItemBase itemBase)
            {
                return itemBase.DisplayName;
            }

            return equipment.GetType().Name;
        }
        else
        {
            // 예: 장비 슬롯에 아이템이 장착되어 있지 않다면 "Empty"와 같은 메시지를 반환하는 로직을 여기에 작성할 수 있습니다.
            return "Empty";
        }
    }

    public void Equip(IEquipable equipment)
    {
        var slot = equipment.Slot;
        // Implementation for equipping an item
        // 예: 장비 슬롯에 아이템을 장착하고, 해당 아이템의 스탯 보너스를 적용하는 로직을 여기에 작성할 수 있습니다.
        if (!equipment.CanEquip(_owner))
        {
            return;
        }
        if (_equippedItems.ContainsKey(equipment.Slot))
        {
            Unequip(slot);
        }
        _equippedItems[equipment.Slot] = equipment;
        equipment.OnEquip(_owner);
    }

    public void Unequip(EquipmentSlot slot)
    {
        // Implementation for unequipping an item
        // 예: 장비 슬롯에서 아이템을 제거하고, 해당 아이템의 스탯 보너스를 제거하는 로직을 여기에 작성할 수 있습니다.
        if (_equippedItems.TryGetValue(slot, out var equipment))
        {
            equipment.OnUnequip(_owner);
            _equippedItems.Remove(slot);
        }
    }

    public IEnumerable<KeyValuePair<EquipmentSlot, IEquipable>> GetEquippedItems()
    {
        return _equippedItems;
    }
}
