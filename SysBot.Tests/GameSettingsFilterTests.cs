using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using SysBot.Pokemon;
using Xunit;

namespace SysBot.Tests;

public class GameSettingsFilterTests
{
    private static readonly GameMode[] AllModes =
        [GameMode.SWSH, GameMode.BDSP, GameMode.LA, GameMode.SV, GameMode.LZA];

    [Fact]
    public void TimingSettings_Filter_MatchesGameSupport()
    {
        var expectedModes = new Dictionary<string, GameMode[]>
        {
            [nameof(TimingSettings.ExtraTimeLoadProfile)] = AllModes,
            [nameof(TimingSettings.ExtraTimeLoadGame)] = AllModes,
            [nameof(TimingSettings.ExtraTimeLoadOverworld)] = [GameMode.BDSP, GameMode.LA, GameMode.SV, GameMode.LZA],
            [nameof(TimingSettings.ExtraTimeReturnHome)] = AllModes,
            [nameof(TimingSettings.ExtraTimeCloseGame)] = AllModes,
            [nameof(TimingSettings.ExtraTimeLoadRaid)] = [GameMode.SWSH],
            [nameof(TimingSettings.ExtraTimeOpenRaid)] = [GameMode.SWSH],
            [nameof(TimingSettings.ExtraTimeEndRaid)] = [GameMode.SWSH],
            [nameof(TimingSettings.ExtraTimeAddFriend)] = [GameMode.SWSH],
            [nameof(TimingSettings.ExtraTimeDeleteFriend)] = [GameMode.SWSH],
            [nameof(TimingSettings.ExtraTimeConnectOnline)] = [GameMode.SWSH, GameMode.SV],
            [nameof(TimingSettings.ReconnectAttempts)] = AllModes,
            [nameof(TimingSettings.ExtraReconnectDelay)] = AllModes,
            [nameof(TimingSettings.ExtraTimeLeaveUnionRoom)] = [GameMode.BDSP],
            [nameof(TimingSettings.ExtraTimeOpenYMenu)] = [GameMode.BDSP],
            [nameof(TimingSettings.ExtraTimeJoinUnionRoom)] = [GameMode.BDSP],
            [nameof(TimingSettings.ExtraTimeLoadPortal)] = [GameMode.SV],
            [nameof(TimingSettings.ExtraTimeOpenBox)] = AllModes,
            [nameof(TimingSettings.ExtraTimeOpenCodeEntry)] = [GameMode.SWSH, GameMode.LA, GameMode.SV, GameMode.LZA],
            [nameof(TimingSettings.KeypressTime)] = AllModes,
            [nameof(TimingSettings.AvoidSystemUpdate)] = AllModes,
        };

        var actualProps = typeof(TimingSettings).GetProperties().Select(p => p.Name).ToArray();
        actualProps.Should().BeEquivalentTo(expectedModes.Keys);

        foreach (var (propName, supported) in expectedModes)
        {
            foreach (var mode in AllModes)
            {
                GameSettingsFilter.IsTimingVisible(mode, propName)
                    .Should().Be(supported.Contains(mode), $"{propName} in {mode}");
            }
        }
    }

    [Fact]
    public void QueueSettings_Filter_MatchesGameSupport()
    {
        var expectedModes = new Dictionary<string, GameMode[]>
        {
            [nameof(QueueSettings.CanQueue)] = AllModes,
            [nameof(QueueSettings.MaxQueueCount)] = AllModes,
            [nameof(QueueSettings.CanDequeueIfProcessing)] = AllModes,
            [nameof(QueueSettings.FlexMode)] = AllModes,
            [nameof(QueueSettings.QueueToggleMode)] = AllModes,
            [nameof(QueueSettings.ThresholdUnlock)] = AllModes,
            [nameof(QueueSettings.ThresholdLock)] = AllModes,
            [nameof(QueueSettings.IntervalOpenFor)] = AllModes,
            [nameof(QueueSettings.IntervalCloseFor)] = AllModes,
            [nameof(QueueSettings.YieldMultCountTrade)] = AllModes,
            [nameof(QueueSettings.YieldMultCountSeedCheck)] = [GameMode.SWSH],
            [nameof(QueueSettings.YieldMultCountClone)] = [GameMode.SWSH, GameMode.LA, GameMode.SV, GameMode.LZA],
            [nameof(QueueSettings.YieldMultCountDump)] = AllModes,
            [nameof(QueueSettings.YieldMultWait)] = AllModes,
            [nameof(QueueSettings.YieldMultWaitTrade)] = AllModes,
            [nameof(QueueSettings.YieldMultWaitSeedCheck)] = [GameMode.SWSH],
            [nameof(QueueSettings.YieldMultWaitClone)] = [GameMode.SWSH, GameMode.LA, GameMode.SV, GameMode.LZA],
            [nameof(QueueSettings.YieldMultWaitDump)] = AllModes,
            [nameof(QueueSettings.EstimatedDelayFactor)] = AllModes,
        };

        var actualProps = typeof(QueueSettings).GetProperties().Select(p => p.Name).ToArray();
        actualProps.Should().BeEquivalentTo(expectedModes.Keys);

        foreach (var (propName, supported) in expectedModes)
        {
            foreach (var mode in AllModes)
            {
                GameSettingsFilter.IsQueueVisible(mode, propName)
                    .Should().Be(supported.Contains(mode), $"{propName} in {mode}");
            }
        }
    }

    [Fact]
    public void DistributionSettings_Filter_MatchesGameSupport()
    {
        var expectedModes = new Dictionary<string, GameMode[]>
        {
            [nameof(DistributionSettings.DistributeWhileIdle)] = AllModes,
            [nameof(DistributionSettings.Shuffled)] = AllModes,
            [nameof(DistributionSettings.LedySpecies)] = AllModes,
            [nameof(DistributionSettings.LedyQuitIfNoMatch)] = AllModes,
            [nameof(DistributionSettings.TradeCode)] = AllModes,
            [nameof(DistributionSettings.RandomCode)] = AllModes,
            [nameof(DistributionSettings.RemainInUnionRoomBDSP)] = [GameMode.BDSP],
            [nameof(DistributionSettings.SynchronizeBots)] = AllModes,
            [nameof(DistributionSettings.SynchronizeDelayBarrier)] = AllModes,
            [nameof(DistributionSettings.SynchronizeTimeout)] = AllModes,
        };

        var actualProps = typeof(DistributionSettings).GetProperties().Select(p => p.Name).ToArray();
        actualProps.Should().BeEquivalentTo(expectedModes.Keys);

        foreach (var (propName, supported) in expectedModes)
        {
            foreach (var mode in AllModes)
            {
                GameSettingsFilter.IsDistributionVisible(mode, propName)
                    .Should().Be(supported.Contains(mode), $"{propName} in {mode}");
            }
        }
    }

    [Fact]
    public void SharedFilters_HideSwshOnlyProperties()
    {
        foreach (var prop in typeof(LegalitySettings).GetProperties())
        {
            var expected = prop.Name != nameof(LegalitySettings.SetBattleVersion);
            GameSettingsFilter.IsSharedLegalityVisible(prop.Name).Should().Be(expected, prop.Name);
        }

        foreach (var prop in typeof(TradeSettings).GetProperties())
        {
            var expected = prop.Name is not (nameof(TradeSettings.CompletedSurprise) or nameof(TradeSettings.CompletedSeedChecks));
            GameSettingsFilter.IsSharedTradeVisible(prop.Name).Should().Be(expected, prop.Name);
        }

        foreach (var prop in typeof(TradeAbuseSettings).GetProperties())
        {
            var expected = prop.Name is not (nameof(TradeAbuseSettings.BlockDetectedBannedUser) or nameof(TradeAbuseSettings.BanIDWhenBlockingUser));
            GameSettingsFilter.IsSharedTradeAbuseVisible(prop.Name).Should().Be(expected, prop.Name);
        }
    }

    [Fact]
    public void ChannelListFilterAndFormatter_BehaveAsExpected()
    {
        foreach (var prop in typeof(RemoteControlAccessList).GetProperties())
        {
            var expected = prop.Name != nameof(RemoteControlAccessList.AllowIfEmpty);
            GameSettingsFilter.IsChannelListVisible(prop.Name).Should().Be(expected, prop.Name);
        }

        var list = new RemoteControlAccessList();
        GameSettingsFilter.FormatChannelList(list).Should().Be("No channels assigned.");
        list.AddIfNew(new RemoteControlAccess { ID = 123, Name = "trades" });
        GameSettingsFilter.FormatChannelList(list).Should().Be("1 channel(s) assigned.");
    }
}

