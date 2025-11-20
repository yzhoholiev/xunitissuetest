using Xunit;

namespace XunitIssueTest;

public class SimpleTests
{
    [Fact]
    [Trait("CUSTOM_TRAIT_NAME", "CUSTOM_TRAIT_VALUE")]
    public void TestWithTraits()
    {
        Assert.True(true);
    }
}