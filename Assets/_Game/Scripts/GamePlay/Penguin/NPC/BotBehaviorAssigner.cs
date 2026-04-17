using System.Collections.Generic;
using UnityEngine;

namespace Game.Penguin
{
    public static class BotBehaviorAssigner
    {
        private const int HideCountMin = 1;
        private const int HideCountMax = 2; 

        public static void Assign(IReadOnlyList<PenguinNpcController> npcs)
        {
            if (npcs == null || npcs.Count == 0) return;

            int total     = npcs.Count;
            int hideCount = Mathf.Min(Random.Range(HideCountMin, HideCountMax + 1), total);
            int remaining = total - hideCount;

            // 50/50 Attack vs Random trong phần còn lại
            int attackCount = Mathf.RoundToInt(remaining * 0.5f);
            int randomCount = remaining - attackCount;

            AssignCounts(npcs, attackCount, randomCount, hideCount);
        }

        private static void AssignCounts(
            IReadOnlyList<PenguinNpcController> npcs,
            int attackCount, int randomCount, int hideCount)
        {
            var indices = ShuffledIndices(npcs.Count);
            int cursor  = 0;

            for (int i = 0; i < attackCount && cursor < npcs.Count; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Attack);

            for (int i = 0; i < hideCount && cursor < npcs.Count; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Hide);

            for (int i = 0; i < randomCount && cursor < npcs.Count; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Random);
        }

        private static int[] ShuffledIndices(int count)
        {
            var indices = new int[count];
            for (int i = 0; i < count; i++) indices[i] = i;

            for (int i = count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (indices[i], indices[j]) = (indices[j], indices[i]);
            }

            return indices;
        }
    }
}