using OpenSteps.Core.Services;

namespace OpenSteps.Tests;

public sealed class SingleFileSizeTests
{
    [Theory]
    [InlineData(0, 65_536)]
    [InlineData(3, 65_540)]
    [InlineData(4, 65_544)]
    [InlineData(3_000_000, 4_065_536)]
    public void Estimate_IsBase64OfTheMediaPlusThePage(long media, long expected)
    {
        Assert.Equal(expected, SingleFileSize.Estimate(media));
    }

    [Theory]
    [InlineData(500_000, "Under 1 MB")]
    [InlineData(10_400_000, "About 10 MB")]
    [InlineData(1_500_000_000, "About 1.4 GB")]
    public void Describe_ReadsLikeAFileSize(long bytes, string expected)
    {
        Assert.Equal(expected, SingleFileSize.Describe(bytes));
    }
}
