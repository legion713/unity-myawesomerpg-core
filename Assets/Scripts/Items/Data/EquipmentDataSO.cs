using UnityEngine;

[CreateAssetMenu(menuName = "Items/Equipment Data", fileName = "NewEquipmentData")]
public class EquipmentDataSO : ItemDataSO
{
    [SerializeField] private EquipmentSlot slot;

    public EquipmentSlot Slot => slot;
}