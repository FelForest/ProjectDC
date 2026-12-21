using System;
using System.Collections.Generic;

public static class BudgetDistributor
{
    public static int Distribute(IReadOnlyList<IEnhanceable> targets, int budget, Random random)
    {
        if (budget < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(budget));
        }

        if (budget == 0 || targets.Count == 0)
        {
            return budget;
        }

        var cuts = new int[targets.Count + 1];
        while (budget > 0)
        {
            int previousBudget = budget;
            // 0과 전체 예산 사이에 경계점을 찍고 인접한 경계의 차이를 지급한다.
            cuts[targets.Count] = budget;
            for (int i = 1; i < targets.Count; i++)
            {
                cuts[i] = (int)(random.NextDouble() * (budget + 1L));
            }
            Array.Sort(cuts);

            for (int i = 0; i < targets.Count; i++)
            {
                int allocated = cuts[i + 1] - cuts[i];
                if (allocated > 0)
                {
                    budget -= allocated - Enhance(targets[i], allocated);
                }
            }

            if (budget < previousBudget)
            {
                continue;
            }

            // 분할 금액이 최소 강화 비용보다 작으면 남은 예산 전체로 다시 시도한다.
            foreach (var target in targets)
            {
                budget = Enhance(target, budget);
                if (budget == 0)
                {
                    break;
                }
            }

            if (budget == previousBudget)
            {
                break;
            }
        }

        return budget;
    }

    private static int Enhance(IEnhanceable target, int budget)
    {
        int remaining = target.Enhance(budget);
        if (remaining < 0 || remaining > budget)
        {
            throw new InvalidOperationException("강화 후 반환된 예산이 올바르지 않습니다.");
        }

        return remaining;
    }

    public static void Shuffle<T>(List<T> list, Random random)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
