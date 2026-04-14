using UnityEngine;

[CreateAssetMenu(menuName = "Items/Weapon Data", fileName = "NewWeaponData")]
public class WeaponDataSO : EquipmentDataSO
{
    [SerializeField] private int minDamage;
    [SerializeField] private int maxDamage;
    [SerializeField] private float attackRange;
    [SerializeField] private bool isTwoHanded;

    public int MinDamage => minDamage;
    public int MaxDamage => maxDamage;
    public float AttackRange => attackRange;
    public bool IsTwoHanded => isTwoHanded;
}