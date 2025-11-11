using System;
using Xunit;
using BettingSystem.Domain.Aggregates.Sportsbooks;

namespace BettingSystem.Tests.Domain
{
    public class SportsbookAggregateTests
    {
        [Fact]
        public void CreateNew_ShouldCreateSportsbookWithCorrectProperties()
        {
            // Arrange
            var sportsbookId = Guid.NewGuid();
            var name = "Draft Kings";
            var country = "USA";

            // Act
            var sportsbook = Sportsbook.CreateNew(sportsbookId, name, country);

            // Assert
            Assert.Equal(sportsbookId, sportsbook.Id);
            Assert.Equal(name, sportsbook.Name);
            Assert.Equal(country, sportsbook.Country);
            Assert.Equal(0m, sportsbook.TotalLiability);
        }

        [Fact]
        public void PlaceBet_ShouldIncreaseCurrentLiability()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "FanDuel", "USA");
            var betId = Guid.NewGuid();
            var accountId = Guid.NewGuid();

            // Act
            sportsbook.PlaceBet(betId, accountId, "NFL_TEAM_A_vs_B", "TEAM_A", 2.5m, 100m);

            // Assert
            var expectedLiability = 100m * (2.5m - 1);
            Assert.Equal(expectedLiability, sportsbook.TotalLiability);
        }

        [Fact]
        public void PlaceBet_WithMultipleBets_ShouldAccumulateLiability()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "DraftKings", "USA");

            // Act
            sportsbook.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "NFL_1", "TEAM_A", 2.5m, 100m);
            sportsbook.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "NBA_1", "TEAM_B", 1.5m, 200m);
            sportsbook.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "MLB_1", "TEAM_C", 2.0m, 150m);

            // Assert
            var expected = (100m * 1.5m) + (200m * 0.5m) + (150m * 1.0m);
            Assert.Equal(expected, sportsbook.TotalLiability);
        }

        [Fact]
        public void PlaceBet_WithZeroStake_ShouldThrowException()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "FanDuel", "USA");

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                sportsbook.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "NFL_1", "TEAM_A", 2.5m, 0m)
            );
        }

        [Fact]
        public void PlaceBet_WithNegativeOdds_ShouldThrowException()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "DraftKings", "USA");

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                sportsbook.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "NFL_1", "TEAM_A", -2.5m, 100m)
            );
        }

        [Fact]
        public void SettleBet_Win_ShouldReduceLiability()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "DraftKings", "USA");
            var betId = Guid.NewGuid();
            sportsbook.PlaceBet(betId, Guid.NewGuid(), "NFL_1", "TEAM_A", 2.5m, 100m);
            var liabilityBefore = sportsbook.TotalLiability;

            // Act
            sportsbook.SettleBet(betId, true, 250m);

            // Assert
            Assert.True(sportsbook.TotalLiability < liabilityBefore);
        }

        [Fact]
        public void SettleBet_Loss_ShouldClearBetFromActive()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "FanDuel", "USA");
            var betId = Guid.NewGuid();
            sportsbook.PlaceBet(betId, Guid.NewGuid(), "NBA_1", "TEAM_B", 1.8m, 200m);
            var activeBetsBeforeSettle = sportsbook.ActiveBets.Count;

            // Act
            sportsbook.SettleBet(betId, false, 0m);

            // Assert
            Assert.True(sportsbook.ActiveBets.Count < activeBetsBeforeSettle);
        }

        [Fact]
        public void SettleMultipleBets_ShouldUpdateLiabilityCorrectly()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "DraftKings", "USA");
            var bet1 = Guid.NewGuid();
            var bet2 = Guid.NewGuid();
            var bet3 = Guid.NewGuid();

            sportsbook.PlaceBet(bet1, Guid.NewGuid(), "NFL_1", "TEAM_A", 2.5m, 100m);
            sportsbook.PlaceBet(bet2, Guid.NewGuid(), "NBA_1", "TEAM_B", 1.5m, 200m);
            sportsbook.PlaceBet(bet3, Guid.NewGuid(), "MLB_1", "TEAM_C", 2.0m, 150m);
            var initialLiability = sportsbook.TotalLiability;

            // Act
            sportsbook.SettleBet(bet1, true, 250m);
            sportsbook.SettleBet(bet2, false, 0m);

            // Assert
            Assert.True(sportsbook.TotalLiability < initialLiability);
            Assert.NotEqual(0m, sportsbook.TotalLiability);
        }

        [Fact]
        public void PlaceBet_WithNegativeStake_ShouldThrowException()
        {
            // Arrange
            var sportsbook = Sportsbook.CreateNew(Guid.NewGuid(), "FanDuel", "USA");

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                sportsbook.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "NFL_1", "TEAM_A", 2.5m, -100m)
            );
        }

        [Fact]
        public void MultipleSportsbook_ShouldHaveIndependentLiabilities()
        {
            // Arrange
            var sportsbook1 = Sportsbook.CreateNew(Guid.NewGuid(), "DraftKings", "USA");
            var sportsbook2 = Sportsbook.CreateNew(Guid.NewGuid(), "FanDuel", "USA");

            // Act
            sportsbook1.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "NFL_1", "TEAM_A", 2.5m, 100m);
            sportsbook2.PlaceBet(Guid.NewGuid(), Guid.NewGuid(), "NBA_1", "TEAM_B", 1.5m, 200m);

            // Assert
            var liability1 = sportsbook1.TotalLiability;
            var liability2 = sportsbook2.TotalLiability;
            Assert.NotEqual(liability1, liability2);
        }
    }
}
