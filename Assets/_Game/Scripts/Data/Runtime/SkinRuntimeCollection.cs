using System;
using System.Collections.Generic;

[Serializable]
public class SkinRuntimeCollection
{
    public List<SkinRuntimeData> items = new();

    public SkinRuntimeCollection() { }
    public SkinRuntimeCollection(List<SkinRuntimeData> items) => this.items = items;

    public SkinRuntimeData Get(string id)
        => items.Find(x => x.Id == id);

    public SkinRuntimeData GetOrCreate(string id)
    {
        var data = Get(id);
        if (data != null) return data;

        data = new SkinRuntimeData(id);
        items.Add(data);
        return data;
    }
}