public abstract class ItemBase
{
    public string Id { get; }
    public string DisplayName { get; }
    public string NameLocalizationKey { get; } // 다국어 지원용 키
    public string DescLocalizationKey { get; } // 다국어 지원용 키
    public ItemCategory Category { get; } // 인벤토리 정렬/필터용
    public int MaxStackSize { get; }          // 최대 스택 수 (1이면 장비류, 99면 소모품류)
    public int SellPrice { get; }             // 판매 가격
    public bool IsQuestItem { get; }      // 드랍/판매 불가 처리용 플래그

    public ItemBase(string id, 
                    string displayName, 
                    string nameLocalizationKey, 
                    string descLocalizationKey, 
                    ItemCategory category, 
                    int maxStackSize, 
                    int sellPrice, 
                    bool isQuestItem)
    {
        Id = id;
        DisplayName = displayName;
        NameLocalizationKey = nameLocalizationKey;
        DescLocalizationKey = descLocalizationKey;
        Category = category;
        MaxStackSize = maxStackSize;
        SellPrice = sellPrice;
        IsQuestItem = isQuestItem;
    }

    public ItemBase(ItemDataSO data)
        : this(data.Id,
               data.DisplayName,
               data.NameLocalizationKey,
               data.DescLocalizationKey,
               data.Category,
               data.MaxStackSize,
               data.SellPrice,
               data.IsQuestItem)
    {
    }
}
