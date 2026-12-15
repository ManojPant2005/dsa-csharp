using Dsa.HashMaps;
using Xunit;

namespace Dsa.Tests.HashMaps;

public class TwoSumTests
{
    [Fact]
    public void FindsPair() =>
        Assert.Equal(new[] { 0, 1 }, TwoSum.Solve(new[] { 2, 7, 11, 15 }, 9));

    [Fact]
    public void ReturnsEmptyWhenNoPair() =>
        Assert.Empty(TwoSum.Solve(new[] { 1, 2 }, 10));
}