//-----------------------------------------------------------------------
// <copyright file="ItemMaturingPolicyTests.cs" company="KsiProgramming">
//     Copyright (c) KsiProgramming. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace GildedRoseKata.ProposedCode.Tests;

using FluentAssertions;

public class ItemMaturingPolicyTests
{
    private readonly ItemMaturingPolicy policy = new();

    [Theory]
    [InlineData(0, 2, 0, 1)]
    [InlineData(10, 5, 9, 4)]
    [InlineData(2, 0, 0, -1)]
    [InlineData(0, 0, 0, -1)]
    public void Mature_WhenKindIsStandard_FollowsExpectedRules(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        var state = new ItemState(new Quality(quality), new SellIn(sellIn));

        var result = this.policy.Mature(new ItemKind.Standard(), state);

        result.Quality.Value.Should().Be(expectedQuality);
        result.SellIn.Value.Should().Be(expectedSellIn);
    }

    [Theory]
    [InlineData(20, 4, 21, 3)]
    [InlineData(20, 0, 22, -1)]
    [InlineData(49, 0, 50, -1)]
    [InlineData(50, 4, 50, 3)]
    [InlineData(50, 0, 50, -1)]
    public void Mature_WhenKindIsAgedBrie_FollowsExpectedRules(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        var state = new ItemState(new Quality(quality), new SellIn(sellIn));

        var result = this.policy.Mature(new ItemKind.AgedBrie(), state);

        result.Quality.Value.Should().Be(expectedQuality);
        result.SellIn.Value.Should().Be(expectedSellIn);
    }

    [Theory]
    [InlineData(20, 15, 21, 14)]
    [InlineData(20, 11, 21, 10)]
    [InlineData(20, 10, 22, 9)]
    [InlineData(20, 6, 22, 5)]
    [InlineData(20, 5, 23, 4)]
    [InlineData(20, 1, 23, 0)]
    [InlineData(20, 0, 0, -1)]
    [InlineData(49, 5, 50, 4)]
    [InlineData(49, 10, 50, 9)]
    [InlineData(49, 15, 50, 14)]
    [InlineData(50, 5, 50, 4)]
    public void Mature_WhenKindIsBackstage_FollowsExpectedRules(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        var state = new ItemState(new Quality(quality), new SellIn(sellIn));

        var result = this.policy.Mature(new ItemKind.Backstage(), state);

        result.Quality.Value.Should().Be(expectedQuality);
        result.SellIn.Value.Should().Be(expectedSellIn);
    }

    [Theory]
    [InlineData(0, 5, 0, 4)]
    [InlineData(5, 5, 3, 4)]
    [InlineData(5, 0, 1, -1)]
    [InlineData(1, 0, 0, -1)]
    public void Mature_WhenKindIsConjured_FollowsExpectedRules(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        var state = new ItemState(new Quality(quality), new SellIn(sellIn));

        var result = this.policy.Mature(new ItemKind.Conjured(), state);

        result.Quality.Value.Should().Be(expectedQuality);
        result.SellIn.Value.Should().Be(expectedSellIn);
    }

    [Fact]
    public void Mature_WhenKindIsSulfuras_PreservesProvidedState()
    {
        var state = ItemState.Create(new ItemKind.Sulfuras(), 80, 0);

        var result = this.policy.Mature(new ItemKind.Sulfuras(), state);

        result.Should().Be(state);
    }

    [Theory]
    [InlineData(10, 5, 11, 4)]
    [InlineData(10, 1, 11, 0)]
    [InlineData(10, 0, 12, -1)]
    [InlineData(10, -1, 12, -2)]
    [InlineData(49, 5, 50, 4)]
    [InlineData(49, 0, 50, -1)]
    [InlineData(48, 0, 50, -1)]
    [InlineData(50, 5, 50, 4)]
    [InlineData(50, 0, 50, -1)]
    [InlineData(50, -3, 50, -4)]
    public void Mature_WhenKindIsMatureCheese_FollowsExpectedRules(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        var state = new ItemState(new Quality(quality), new SellIn(sellIn));

        var result = this.policy.Mature(new ItemKind.MatureCheese(), state);

        result.Quality.Value.Should().Be(expectedQuality);
        result.SellIn.Value.Should().Be(expectedSellIn);
    }

    [Theory]
    [InlineData(0, 5, 1, 4)]
    [InlineData(0, 0, 2, -1)]
    [InlineData(0, -3, 2, -4)]
    [InlineData(1, 5, 2, 4)]
    [InlineData(1, 0, 3, -1)]
    [InlineData(1, -3, 3, -4)]
    [InlineData(49, 5, 50, 4)]
    [InlineData(49, 0, 50, -1)]
    [InlineData(49, -3, 50, -4)]
    [InlineData(50, 5, 50, 4)]
    [InlineData(50, 0, 50, -1)]
    [InlineData(50, -3, 50, -4)]
    public void Mature_WhenKindIsMatureCheese_RespectsQualityBoundaries(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        var state = new ItemState(new Quality(quality), new SellIn(sellIn));

        var result = this.policy.Mature(new ItemKind.MatureCheese(), state);

        result.Quality.Value.Should().Be(expectedQuality);
        result.SellIn.Value.Should().Be(expectedSellIn);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(0)]
    [InlineData(-3)]
    public void Mature_WhenKindIsMatureCheeseAndQualityIsNegative_NeverReturnsNegativeQuality(int sellIn)
    {
        var state = ItemState.Create(new ItemKind.MatureCheese(), -5, sellIn);

        var result = this.policy.Mature(new ItemKind.MatureCheese(), state);

        result.Quality.Value.Should().BeGreaterThanOrEqualTo(0);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(0)]
    [InlineData(-3)]
    public void Mature_WhenKindIsMatureCheeseAndQualityIsAboveMaximum_ReturnsMaximumQuality(int sellIn)
    {
        var state = ItemState.Create(new ItemKind.MatureCheese(), 70, sellIn);

        var result = this.policy.Mature(new ItemKind.MatureCheese(), state);

        result.Quality.Value.Should().Be(50);
    }

    [Theory]
    [InlineData(-10, 5)]
    [InlineData(0, 3)]
    [InlineData(10, 0)]
    [InlineData(25, -5)]
    [InlineData(49, 1)]
    [InlineData(50, 0)]
    [InlineData(70, 2)]
    public void Mature_WhenKindIsMatureCheeseOverManyDays_KeepsQualityWithinBounds(int quality, int sellIn)
    {
        var kind = new ItemKind.MatureCheese();
        var state = ItemState.Create(kind, quality, sellIn);

        for (var day = 0; day < 200; day++)
        {
            state = this.policy.Mature(kind, state);

            state.Quality.Value.Should().BeInRange(0, 50);
        }

        state.SellIn.Value.Should().Be(sellIn - 200);
    }
}