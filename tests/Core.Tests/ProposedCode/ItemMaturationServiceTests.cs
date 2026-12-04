//-----------------------------------------------------------------------
// <copyright file="ItemMaturationServiceTests.cs" company="KsiProgramming">
//     Copyright (c) KsiProgramming. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace GildedRoseKata.ProposedCode.Tests;

using System.Collections.Generic;
using System.Linq;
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
    [InlineData("Mature Cheese", 10, 5, 11, 4)]
    [InlineData("Mature Cheese", 10, 1, 11, 0)]
    [InlineData("Mature Cheese", 10, 0, 12, -1)]
    [InlineData("Mature Cheese", 10, -1, 12, -2)]
    [InlineData("Mature Cheese", 49, 5, 50, 4)]
    [InlineData("Mature Cheese", 49, 0, 50, -1)]
    [InlineData("Mature Cheese", 50, 5, 50, 4)]
    [InlineData("mature cheese", 10, 5, 9, 4)]
    [InlineData("Mature Cheese Wheel", 10, 5, 9, 4)]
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

    [Fact]
    public void Mature_InMixedInventory_KeepsExistingProductsUnchangedAndMaturesMatureCheese()
    {
        var service = new ItemMaturationService();
        var inventory = new List<Item>
        {
            new() { Name = "Mature Cheese", Quality = 10, SellIn = 5 },
            new() { Name = "Aged Brie", Quality = 10, SellIn = 2 },
            new() { Name = "Backstage passes to a TAFKAL80ETC concert", Quality = 20, SellIn = 10 },
            new() { Name = "Sulfuras, Hand of Ragnaros", Quality = 80, SellIn = 0 },
            new() { Name = "Conjured Mana Cake", Quality = 10, SellIn = 5 },
            new() { Name = "Elixir of the Mongoose", Quality = 10, SellIn = 5 },
        };

        var results = inventory.Select(service.Mature).ToList();

        results.Select(r => (r.Name, r.Quality, r.SellIn)).Should().Equal(
            ("Mature Cheese", 11, 4),
            ("Aged Brie", 11, 1),
            ("Backstage passes to a TAFKAL80ETC concert", 22, 9),
            ("Sulfuras, Hand of Ragnaros", 80, 0),
            ("Conjured Mana Cake", 8, 4),
            ("Elixir of the Mongoose", 9, 4));
        results[0].Quality.Should().NotBe(inventory[0].Quality);
        results[0].SellIn.Should().NotBe(inventory[0].SellIn);
    }

    [Fact]
    public void Mature_WhenMatureCheese_DoesNotMutateInputItem()
    {
        var service = new ItemMaturationService();
        var item = new Item { Name = "Mature Cheese", Quality = 10, SellIn = 5 };

        var result = service.Mature(item);

        item.Name.Should().Be("Mature Cheese");
        item.Quality.Should().Be(10);
        item.SellIn.Should().Be(5);
        result.Should().NotBeSameAs(item);
    }

    [Fact]
    public void Mature_WhenMatureCheeseUpdatedTwiceWithIdenticalInputs_ReturnsIdenticalResults()
    {
        var service = new ItemMaturationService();
        var first = service.Mature(new Item { Name = "Mature Cheese", Quality = 10, SellIn = 0 });
        var second = service.Mature(new Item { Name = "Mature Cheese", Quality = 10, SellIn = 0 });

        second.Name.Should().Be(first.Name);
        second.Quality.Should().Be(first.Quality);
        second.SellIn.Should().Be(first.SellIn);
    }

    [Fact]
    public void Mature_WhenMultipleItemsOverMultipleDays_EachItemEvolvesIndependently()
    {
        const int days = 10;
        var service = new ItemMaturationService();
        var starts = new[]
        {
            ("Mature Cheese", 10, 3),
            ("Mature Cheese", 45, 1),
            ("Aged Brie", 10, 2),
            ("Elixir of the Mongoose", 20, 4),
            ("Mature Cheese Wheel", 20, 4),
        };

        var inventory = starts.Select(s => new Item { Name = s.Item1, Quality = s.Item2, SellIn = s.Item3 }).ToList();
        for (var day = 0; day < days; day++)
        {
            inventory = inventory.Select(service.Mature).ToList();
        }

        for (var i = 0; i < starts.Length; i++)
        {
            var single = new Item { Name = starts[i].Item1, Quality = starts[i].Item2, SellIn = starts[i].Item3 };
            for (var day = 0; day < days; day++)
            {
                single = service.Mature(single);
            }

            inventory[i].Name.Should().Be(single.Name);
            inventory[i].Quality.Should().Be(single.Quality);
            inventory[i].SellIn.Should().Be(single.SellIn);
        }

        // 10/3: +1 for three days (sellIn after update 2, 1, 0), then +2 for seven days.
        inventory[0].Quality.Should().Be(27);
        inventory[0].SellIn.Should().Be(-7);

        // 45/1: 46, 48, 50, then capped.
        inventory[1].Quality.Should().Be(50);
        inventory[1].SellIn.Should().Be(-9);
    }

    [Theory]
    [InlineData(-5, 5)]
    [InlineData(-5, 0)]
    [InlineData(70, 5)]
    [InlineData(70, 0)]
    public void Mature_WhenMatureCheeseQualityIsOutOfRange_ReturnsQualityWithinBounds(int quality, int sellIn)
    {
        var service = new ItemMaturationService();
        var item = new Item { Name = "Mature Cheese", Quality = quality, SellIn = sellIn };

        var result = service.Mature(item);

        result.Quality.Should().BeInRange(0, 50);
        result.SellIn.Should().Be(sellIn - 1);
    }
}
