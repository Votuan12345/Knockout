public class GachaResult
{
    public bool        IsSuccess;
    public GachaItemSO Item;
    public GachaFailReason FailReason;
    public bool        IsDuplicate; 

    public static GachaResult Success(GachaItemSO item, bool isDuplicate = false)
        => new() { IsSuccess = true, Item = item, IsDuplicate = isDuplicate };

    public static GachaResult Fail(GachaFailReason reason)
        => new() { IsSuccess = false, FailReason = reason };
}