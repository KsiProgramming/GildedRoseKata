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
    [InlineData(5, 10, 11, 4)]
    [InlineData(1, 10, 11, 0)]
    [InlineData(0, 10, 12, -1)]
    [InlineData(-1, 10, 12, -2)]
    [InlineData(5, 49, 50, 4)]
    [InlineData(0, 49, 50, -1)]
    [InlineData(5, 50, 50, 4)]
    [InlineData(0, 50, 50, -1)]
    [InlineData(5, -5, 1, 4)]
    [InlineData(5, 100, 50, 4)]
    public void Mature_MatureCheese_UsesStartingSellInAndClampsQuality(int sellIn, int quality, int expectedQuality, int expectedSellIn)
    {
        var service = new ItemMaturationService();
        var item = new Item
        {
            Name = "Mature Cheese",
            Quality = quality,
            SellIn = sellIn,
        };

        var result = service.Mature(item);

        result.Quality.Should().Be(expectedQuality);
        result.SellIn.Should().Be(expectedSellIn);
    }

    [Fact]
    public void Mature_MatureCheese_DoesNotMutateInputItem()
    {
        var service = new ItemMaturationService();
        var item = new Item
        {
            Name = "Mature Cheese",
            Quality = 10,
            SellIn = 5,
        };

        var result = service.Mature(item);

        result.Should().NotBeSameAs(item);
        item.Quality.Should().Be(10);
        item.SellIn.Should().Be(5);
        result.Quality.Should().Be(11);
        result.SellIn.Should().Be(4);
    }

    [Fact]
    public void Mature_HandlesMultipleMatureCheeseItemsInMixedInventory()
    {
        var service = new ItemMaturationService();
        var inventory = new[]
        {
            new Item { Name = "Mature Cheese", Quality = 10, SellIn = 5 },
            new Item { Name = "Aged Brie", Quality = 10, SellIn = 2 },
            new Item { Name = "Mature Cheese", Quality = 49, SellIn = 0 },
            new Item { Name = "Sulfuras, Hand of Ragnaros", Quality = 80, SellIn = 0 },
        };

        var results = new[]
        {
            service.Mature(inventory[0]),
            service.Mature(inventory[1]),
            service.Mature(inventory[2]),
            service.Mature(inventory[3]),
        };

        results.Should().BeEquivalentTo(new[]
        {
            new Item { Name = "Mature Cheese", Quality = 11, SellIn = 4 },
            new Item { Name = "Aged Brie", Quality = 11, SellIn = 1 },
            new Item { Name = "Mature Cheese", Quality = 50, SellIn = -1 },
            new Item { Name = "Sulfuras, Hand of Ragnaros", Quality = 80, SellIn = 0 },
        }, options => options.WithStrictOrdering());
    }

    [Theory]
    [InlineData("Mature cheese")]
    [InlineData("Mature Cheese ")]
    [InlineData("Mature Cheese Extra")]
    public void Mature_SimilarButNonExactNames_UseStandardRules(string name)
    {
        var service = new ItemMaturationService();
        var item = new Item
        {
            Name = name,
            Quality = 10,
            SellIn = 5,
        };

        var result = service.Mature(item);

        result.Name.Should().Be(name);
        result.Quality.Should().Be(9);
        result.SellIn.Should().Be(4);
    }
}
