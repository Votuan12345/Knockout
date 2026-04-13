using System.Collections.Generic;
using UnityEngine;

namespace Game.Penguin
{
    public static class BotBehaviorAssigner
    {
        /// <summary>
        /// Assign theo số lượng cố định từ LevelDataSO.
        /// </summary>
        public static void Assign(IReadOnlyList<PenguinNpcController> npcs, LevelDataSO levelData)
        {
            if (npcs == null || npcs.Count == 0) return;

            int attackCount;
            int hideCount;
            int randomCount;

            if (levelData == null || levelData.randomMap)
            {
                // Random map → random difficulty + tính số bot
                ComputeRandomCounts(npcs.Count, out attackCount, out randomCount, out hideCount);
            }
            else
            {
                attackCount = levelData.attackCount;
                hideCount   = levelData.hideCount;
                randomCount = levelData.randomCount;
            }

            AssignCounts(npcs, attackCount, randomCount, hideCount);
        }

        /// <summary>
        /// Random difficulty (Easy/Normal/Hard) rồi tính số bot.
        /// </summary>
        private static void ComputeRandomCounts(int total, out int attackCount,
                                                 out int randomCount, out int hideCount)
        {
            // Random Easy/Normal/Hard
            var difficulties = new[] { Difficulty.Easy, Difficulty.Normal, Difficulty.Hard };
            var diff = difficulties[Random.Range(0, difficulties.Length)];

            // Hide cố định theo difficulty
            hideCount = diff switch
            {
                Difficulty.Easy   => 0,
                Difficulty.Normal => 1,
                Difficulty.Hard   => 2,
                _                 => 0
            };

            hideCount = Mathf.Min(hideCount, total);

            int remaining = total - hideCount;

            // Split attack/random ngẫu nhiên trong phần còn lại
            attackCount = Random.Range(0, remaining + 1);
            randomCount = remaining - attackCount;
        }

        private static void AssignCounts(IReadOnlyList<PenguinNpcController> npcs,
                                          int attackCount, int randomCount, int hideCount)
        {
            int total = npcs.Count;

            // Clamp tổng không vượt quá số NPC
            int sum = attackCount + randomCount + hideCount;
            if (sum > total)
            {
                // Scale down giữ tỉ lệ
                float scale = (float)total / sum;
                attackCount = Mathf.FloorToInt(attackCount * scale);
                hideCount   = Mathf.FloorToInt(hideCount   * scale);
                randomCount = total - attackCount - hideCount;
            }
            else if (sum < total)
            {
                // Phần thiếu → bù vào random
                randomCount += total - sum;
            }

            var indices = ShuffledIndices(total);
            int cursor  = 0;

            for (int i = 0; i < attackCount && cursor < total; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Attack);

            for (int i = 0; i < hideCount && cursor < total; i++, cursor++)
                npcs[indices[cursor]].SetBehavior(BotBehavior.Hide);

            for (int i = 0; i < randomCount && cursor < total; i++, cursor++)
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