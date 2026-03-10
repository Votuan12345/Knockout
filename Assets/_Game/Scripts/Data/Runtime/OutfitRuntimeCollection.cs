using System;
using System.Collections.Generic;

[Serializable] public class OutfitRuntimeCollection : SkinRuntimeCollection
{
    public OutfitRuntimeCollection() { }
    public OutfitRuntimeCollection(List<SkinRuntimeData> items) : base(items) { }
}

[Serializable] public class PenguinSkinRuntimeCollection : SkinRuntimeCollection
{
    public PenguinSkinRuntimeCollection() { }
    public PenguinSkinRuntimeCollection(List<SkinRuntimeData> items) : base(items) { }
}

[Serializable] public class ArrowSkinRuntimeCollection   : SkinRuntimeCollection
{
    public ArrowSkinRuntimeCollection() { }
    public ArrowSkinRuntimeCollection(List<SkinRuntimeData> items) : base(items) { }
}