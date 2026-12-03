using System.Collections.Generic;

namespace SysBot.Pokemon;

/// <summary>
/// Helpers defining which settings properties belong only to specific games.
/// </summary>
public static class GameSettingsFilter
{
    private static readonly HashSet<string> SwshOnlyTimings =
    [
        nameof(TimingSettings.ExtraTimeLoadRaid),
        nameof(TimingSettings.ExtraTimeOpenRaid),
        nameof(TimingSettings.ExtraTimeEndRaid),
        nameof(TimingSettings.ExtraTimeAddFriend),
        nameof(TimingSettings.ExtraTimeDeleteFriend),
    ];

    private static readonly HashSet<string> BdspOnlyTimings =
    [
        nameof(TimingSettings.ExtraTimeLeaveUnionRoom),
        nameof(TimingSettings.ExtraTimeOpenYMenu),
        nameof(TimingSettings.ExtraTimeJoinUnionRoom),
    ];

    private static readonly HashSet<string> SwshOnlyQueues =
    [
        nameof(QueueSettings.YieldMultCountSeedCheck),
        nameof(QueueSettings.YieldMultWaitSeedCheck),
    ];

    private static readonly HashSet<string> CloneQueues =
    [
        nameof(QueueSettings.YieldMultCountClone),
        nameof(QueueSettings.YieldMultWaitClone),
    ];

    private static readonly HashSet<string> SwshOnlyTradeCounts =
    [
        nameof(TradeSettings.CompletedSurprise),
        nameof(TradeSettings.CompletedSeedChecks),
    ];

    private static readonly HashSet<string> SwshOnlyTradeAbuse =
    [
        nameof(TradeAbuseSettings.BlockDetectedBannedUser),
        nameof(TradeAbuseSettings.BanIDWhenBlockingUser),
    ];

    public static bool IsTimingVisible(GameMode mode, string propName)
    {
        if (SwshOnlyTimings.Contains(propName))
            return mode == GameMode.SWSH;
        if (BdspOnlyTimings.Contains(propName))
            return mode == GameMode.BDSP;
        if (propName == nameof(TimingSettings.ExtraTimeLoadPortal))
            return mode == GameMode.SV;
        if (propName == nameof(TimingSettings.ExtraTimeConnectOnline))
            return mode is GameMode.SWSH or GameMode.SV;
        if (propName == nameof(TimingSettings.ExtraTimeLoadOverworld))
            return mode != GameMode.SWSH;
        if (propName == nameof(TimingSettings.ExtraTimeOpenCodeEntry))
            return mode != GameMode.BDSP;
        return true;
    }

    public static bool IsDistributionVisible(GameMode mode, string propName)
        => propName != nameof(DistributionSettings.RemainInUnionRoomBDSP) || mode == GameMode.BDSP;

    public static bool IsQueueVisible(GameMode mode, string propName)
    {
        if (SwshOnlyQueues.Contains(propName))
            return mode == GameMode.SWSH;
        if (CloneQueues.Contains(propName))
            return mode != GameMode.BDSP;
        return true;
    }

    public static bool IsSharedLegalityVisible(string propName)
        => propName != nameof(LegalitySettings.SetBattleVersion);

    public static bool IsSharedTradeVisible(string propName)
        => !SwshOnlyTradeCounts.Contains(propName);

    public static bool IsSharedTradeAbuseVisible(string propName)
        => !SwshOnlyTradeAbuse.Contains(propName);

    public static bool IsChannelListVisible(string propName)
        => propName != nameof(RemoteControlAccessList.AllowIfEmpty);

    public static string FormatChannelList(RemoteControlAccessList list)
        => list.List.Count == 0 ? "No channels assigned." : $"{list.List.Count} channel(s) assigned.";
}

