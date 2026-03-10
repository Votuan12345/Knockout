using System.Collections.Generic;

public interface ISkinDatabase
{
    IReadOnlyList<SkinDataSO> GetAll();
}