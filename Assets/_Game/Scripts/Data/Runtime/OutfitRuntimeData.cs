using System;

[Serializable] public class OutfitRuntimeData : SkinRuntimeData
{
    public OutfitRuntimeData(string id) : base(id) { }
}

[Serializable] public class PenguinSkinRuntimeData : SkinRuntimeData
{
    public PenguinSkinRuntimeData(string id) : base(id) { }
}

[Serializable] public class ArrowSkinRuntimeData : SkinRuntimeData
{
    public ArrowSkinRuntimeData(string id) : base(id) { }
}