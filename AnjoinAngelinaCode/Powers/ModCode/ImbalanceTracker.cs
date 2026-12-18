using MegaCrit.Sts2.Core.Entities.Players;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>
/// 记录「本回合每位玩家施加失衡的次数」（按目标计，一次多目标算多次）。
/// 供「对称重力」在打出时读取。
/// </summary>
public static class ImbalanceTracker
{
    private static readonly Dictionary<ulong, int> Counts = new();

    public static void Reset(Player player)
    {
        Counts[player.NetId] = 0;
    }

    public static void Add(Player player)
    {
        Counts[player.NetId] = Get(player) + 1;
    }

    public static int Get(Player player)
    {
        return Counts.TryGetValue(player.NetId, out int value) ? value : 0;
    }
}
