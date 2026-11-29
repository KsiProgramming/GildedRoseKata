//-----------------------------------------------------------------------
// <copyright file="ItemMaturationServiceTests.cs" company="KsiProgramming">
//     Copyright (c) KsiProgramming. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace GildedRoseKata.ProposedCode.Tests;

using FluentAssertions;
using GildedRoseKata.OriginalCode;

public class ItemMaturationServiceTests
{
    [Theory]
    [InlineData("Elixir of the Mongoose", 10, 5, 9, 4)]
    [InlineData("Aged Brie", 10, 2, 11, 1)]
    [InlineData("AgedBrie", 10, 2, 11, 1)]
    [InlineData("Backstage passes to a TAFKAL80ETC concert", 20, 10, 22, 9)]
    [InlineData("Backstage", 20, 5, 23, 4)]
    [InlineData("Conjured Mana Cake", 10, 5, 8, 4)]
    [InlineData("Conjured", 10, 0, 6, -1)]
    [InlineData("Sulfuras, Hand of Ragnaros", 80, 0, 80, 0)]
    public void Mature_UsesExpectedRulesForResolvedItemKinds(string name, int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        var service = new ItemMaturationService();
        var item = new Item
        {
            Name = name,
            Quality = quality,
            SellIn = sellIn,
        };

        var result = service.Mature(item);

        result.Quality.Should().Be(expectedQuality);
        result.SellIn.Should().Be(expectedSellIn);
    }

    [Theory]
    [InlineData(40, 12, 41, 11)]
    [InlineData(40, 10, 42, 9)]
    [InlineData(49, 5, 50, 4)]
    [InlineData(40, 0, 0, -1)]
    [InlineData(1, -1, 0, -2)]
    public void F001_DragonEggMaturesThroughGrowthHatchingAndDecayStages(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        ItemKind.FromName("Dragon Egg").Should().NotBeOfType<ItemKind.Standard>();

        var result = new ItemMaturationService().Mature(new Item
        {
            Name = "Dragon Egg",
            Quality = quality,
            SellIn = sellIn,
        });

        result.Quality.Should().Be(expectedQuality);
        result.SellIn.Should().Be(expectedSellIn);
    }

    [Theory]
    [InlineData(48, 14, 50, 13)]
    [InlineData(10, 13, 9, 12)]
    [InlineData(3, 0, 1, -1)]
    [InlineData(1, -1, 0, -2)]
    public void F002_MoonlitElixirFollowsLunarAndSpoilageCycles(int quality, int sellIn, int expectedQuality, int expectedSellIn)
    {
        ItemKind.FromName("Moonlit Elixir").Should().NotBeOfType<ItemKind.Standard>();

        var result = new ItemMaturationService().Mature(new Item
        {
            Name = "Moonlit Elixir",
            Quality = quality,
            SellIn = sellIn,
        });

        result.Quality.Should().Be(expectedQuality);
        result.SellIn.Should().Be(expectedSellIn);
    }
}
