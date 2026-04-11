using System.Collections.Generic;
using UnityEngine;

namespace Game.Penguin
{
    public static class BotBehaviorAssigner
    {
        // Tỉ lệ số lượng theo difficulty, thứ tự: Hide, Random, Attack
        private static readonly Dictionary<Difficulty, (float hide, float random, float attack)> _ratios
            = new()
            {
                { Difficulty.Tutorial, (1.00f, 0.00f, 0.00f) },
                { Difficulty.Easy,     (0.75f, 0.25f, 0.00f) },
                { Difficulty.Normal,   (0.50f, 0.30f, 0.20f) },
                { Difficulty.Hard,     (0.10f, 0.40f, 0.50f) },
            };

        /// <summary>
        /// Assign BotBehavior cho từng NPC theo tỉ lệ difficulty.
        /// Đảm bảo đúng số lượng từng loại, không random từng bot riêng lẻ.
        /// </summary>
        public static void Assign(IReadOnlyList<PenguinNpcController> npcs, Difficulty difficulty)
        {
            if (npcs == null || npcs.Count == 0) return;

            if (!_ratios.TryGetValue(difficulty, out var ratio))
                ratio = (1f, 0f, 0f);

            int total     = npcs.Count;
            int hideCount = Mathf.RoundToInt(ratio.hide   * total);
            int atkCount  = Mathf.RoundToInt(ratio.attack * total);
            // Random nhận phần còn lại để tổng luôn = total
            int rndCount  = total - hideCount - atkCount;

            // Clamp tránh âm do rounding
            hideCount = Mathf.Max(0, hideCount);
            atkCount  = Mathf.Max(0, atkCount);
            rndCount  = Mathf.Max(0, rndCount);

            // Shuffle index để assign ngẫu nhiên vị trí, không phải luôn bot đầu = Hide
            var indices = ShuffledIndices(total);

            int cursor = 0;
            for (int i = 0; i < hideCount && cursor < total; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Hide);

            for (int i = 0; i < atkCount && cursor < total; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Attack);

            for (int i = 0; i < rndCount && cursor < total; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Random);
        }

        private static int[] ShuffledIndices(int count)
        {
            var indices = new int[count];
            for (int i = 0; i < count; i++) indices[i] = i;

            for (int i = count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (indices[i], indices[j]) = (indices[j], indices[i]); 
            }

            return indices;
        }
    }
}