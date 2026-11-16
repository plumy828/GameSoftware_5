
public static class GoldRewardTransfer
{
    private static bool hasReward;
    private static int startCoins;
    private static int endCoins;

    public static void SetReward(int start, int end)
    {
        startCoins = start;
        endCoins = end;
        hasReward = true;
    }

    public static bool TryConsume(
        out int start, out int end)
    {
        start = startCoins;
        end = endCoins;

        if (!hasReward)
            return false;

        hasReward = false;
        return true;
    }
}