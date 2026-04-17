using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Weapon Data", fileName = "NewWeaponData")]
public class WeaponDataSO : EquipmentDataSO
{
    [SerializeField] private int minDamage;
    [SerializeField] private int maxDamage;
    [SerializeField] private float attackRange;
    [SerializeField] private bool isTwoHanded;
    [SerializeField] private WeaponTag[] weaponTags; // 무기 태그를 나타내는 배열

    public int MinDamage => minDamage;
    public int MaxDamage => maxDamage;
    public float AttackRange => attackRange;
    public bool IsTwoHanded => isTwoHanded;
    public WeaponTag[] WeaponTags => weaponTags; // 무기 태그를 반환하는 프로퍼티

    private void Reset()
    {
        // 생성될 때 기본값을 MainHand로 맞춰줍니다.
        slot = EquipmentSlot.MainHand;        
    }
}