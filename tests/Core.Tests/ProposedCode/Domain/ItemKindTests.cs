//-----------------------------------------------------------------------
// <copyright file="ItemKindTests.cs" company="KsiProgramming">
//     Copyright (c) KsiProgramming. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace GildedRoseKata.ProposedCode.Tests;

using FluentAssertions;

public class ItemKindTests
{
    [Theory]
    [InlineData("Aged Brie", typeof(ItemKind.AgedBrie))]
    [InlineData("AgedBrie", typeof(ItemKind.AgedBrie))]
    [InlineData("Backstage passes to a TAFKAL80ETC concert", typeof(ItemKind.Backstage))]
    [InlineData("Backstage", typeof(ItemKind.Backstage))]
    [InlineData("Conjured Mana Cake", typeof(ItemKind.Conjured))]
    [InlineData("Conjured", typeof(ItemKind.Conjured))]
    [InlineData("Sulfuras, Hand of Ragnaros", typeof(ItemKind.Sulfuras))]
    [InlineData("Mature Cheese", typeof(ItemKind.MatureCheese))]
    [InlineData("Elixir of the Mongoose", typeof(ItemKind.Standard))]
    public void FromName_MapsNamesToExpectedKinds(string itemName, Type expectedType)
    {
        var result = ItemKind.FromName(itemName);

        result.Should().BeOfType(expectedType);
    }

    [Theory]
    [InlineData("mature cheese")]
    [InlineData("MATURE CHEESE")]
    [InlineData("Mature Cheese Wheel")]
    [InlineData(" Mature Cheese")]
    [InlineData("MatureCheese")]
    public void FromName_WhenNameIsSimilarToMatureCheese_MapsToStandard(string itemName)
    {
        var result = ItemKind.FromName(itemName);

        result.Should().BeOfType<ItemKind.Standard>();
    }
}