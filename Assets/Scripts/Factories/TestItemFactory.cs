using UnityEngine;

public class TestItemFactory
{
    // 진짜 Factory는 아니고 Test용 스크립트입니다. ItemBase 클래스의 메서드들을 호출해서 summary 주석이 잘 보이는지 확인해보자.
    public WeaponItem CreateItem()
    {
        var weaponTags = new WeaponTag[] { WeaponTag.Fire, WeaponTag.Slashing };
        return new WeaponItem("weapon001", "Weapon", "weapon_name", "weapon_desc", ItemCategory.Equipment, 1, 100, false, EquipmentSlot.MainHand, 2, 5, 1.5f, false, weaponTags);
    }
}
