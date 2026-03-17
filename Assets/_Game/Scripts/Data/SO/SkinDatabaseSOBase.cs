using System.Collections.Generic;
using UnityEngine;

public abstract class SkinDatabaseSOBase : ScriptableObject, ISkinDatabase
{
    public abstract IReadOnlyList<SkinDataSO> GetAll();
    public abstract SkinDataSO GetById(string id);
    public abstract SkinDataSO GetFirst();
    public abstract SkinType GetSkinType();
}