using UnityEngine;

[CreateAssetMenu(menuName = "Items/Equipment Data", fileName = "NewEquipmentData")]
public class EquipmentDataSO : ItemDataSO
{
    [SerializeField] protected EquipmentSlot slot;

    public EquipmentSlot Slot => slot;

    private void Reset()
    {
        // 생성될 때 기본값을 Equipment로 맞춰줍니다.
        category = ItemCategory.Equipment;
    }
}