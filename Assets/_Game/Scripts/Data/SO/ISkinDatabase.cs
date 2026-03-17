using System.Collections.Generic;

public interface ISkinDatabase
{
    IReadOnlyList<SkinDataSO> GetAll();
    SkinDataSO GetById(string id);
    SkinType GetSkinType();
}