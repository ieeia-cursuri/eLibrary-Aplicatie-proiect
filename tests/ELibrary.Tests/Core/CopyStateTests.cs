using ELibrary.Core.Models;

namespace ELibrary.Tests.Core;

/// <summary>Starile exemplarelor: codurile din baza de date si regula de imprumut.</summary>
public class CopyStateTests
{
    [Theory]
    [InlineData("NOU", CopyState.New)]
    [InlineData("BUN", CopyState.Good)]
    [InlineData("UZAT", CopyState.Worn)]
    [InlineData("DETERIORAT", CopyState.Damaged)]
    [InlineData("PIERDUT", CopyState.Lost)]
    [InlineData("CASAT", CopyState.Discarded)]
    public void FromCode_AndToCode_AreInverse(string code, CopyState state)
    {
        Assert.Equal(state, CopyStates.FromCode(code));
        Assert.Equal(code, state.ToCode());
    }

    [Fact]
    public void FromCode_IgnoresCaseAndSpaces()
    {
        Assert.Equal(CopyState.Worn, CopyStates.FromCode(" uzat "));
    }

    [Fact]
    public void FromCode_RejectsUnknownCodes()
    {
        var ex = Assert.Throws<ArgumentException>(() => CopyStates.FromCode("RUPT"));
        Assert.Contains("RUPT", ex.Message);
    }

    [Theory]
    [InlineData(CopyState.New, true)]
    [InlineData(CopyState.Good, true)]
    [InlineData(CopyState.Worn, true)]
    [InlineData(CopyState.Damaged, false)]
    [InlineData(CopyState.Lost, false)]
    [InlineData(CopyState.Discarded, false)]
    public void IsLendable_FollowsTheLibraryRule(CopyState state, bool expected)
    {
        Assert.Equal(expected, state.IsLendable());
    }
}
