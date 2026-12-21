//-----------------------------------------------------------------------
// <copyright file="UpdateQualityServiceTests.cs" company="KsiProgramming">
//     Copyright (c) KsiProgramming. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace GildedRoseKata.OriginalCode.Tests;

using FluentAssertions;

public class UpdateQualityServiceTests
{
    [Theory]
    [InlineData(10, 1, 8, 0)]
    [InlineData(10, -1, 6, -2)]
    [InlineData(2, -1, 0, -2)]
    [InlineData(0, -1, 0, -2)]
    [InlineData(60, 1, 50, 0)]
    public void UpdateQuality_WhenItemIsFreshFlowers_DecreasesAndClampsQuality(
        int quality,
        int sellIn,
        int expectedQuality,
        int expectedSellIn)
    {
        var item = new Item
        {
            Name = "Fresh Flowers",
            Quality = quality,
            SellIn = sellIn,
        };
        var service = new UpdateQualityService(new List<Item> { item });

        service.UpdateQuality();

        item.Quality.Should().Be(expectedQuality);
        item.SellIn.Should().Be(expectedSellIn);
    }

    [Fact]
    public void UpdateQuality_WhenFreshFlowersSellInIsZero_AppliesExpiredQualityLossAndDecrementsSellIn()
    {
        var item = new Item
        {
            Name = "Fresh Flowers",
            Quality = 10,
            SellIn = 0,
        };
        var service = new UpdateQualityService(new List<Item> { item });

        service.UpdateQuality();

        item.Quality.Should().Be(6);
        item.SellIn.Should().Be(-1);
    }
}
