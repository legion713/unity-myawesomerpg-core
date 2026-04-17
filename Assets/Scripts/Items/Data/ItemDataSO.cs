using UnityEngine;

[CreateAssetMenu(menuName = "Items/Item Data", fileName = "NewItemData")]
public class ItemDataSO : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private string nameLocalizationKey;
    [SerializeField] private string descLocalizationKey;
    [SerializeField] protected ItemCategory category;
    [SerializeField] private int maxStackSize = 1;
    [SerializeField] private int sellPrice;
    [SerializeField] private bool isQuestItem;

    public string Id => id;
    public string DisplayName => displayName;
    public string NameLocalizationKey => nameLocalizationKey;
    public string DescLocalizationKey => descLocalizationKey;
    public ItemCategory Category => category;
    public int MaxStackSize => maxStackSize;
    public int SellPrice => sellPrice;
    public bool IsQuestItem => isQuestItem;
}