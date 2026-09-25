using Presentation.Common.Helpers;
using Xunit;

namespace Presentation.Services.Tests;

public class VietnameseStringHelperTests
{
    [Theory]
    [InlineData("  Đặng   Thị\tHỒNG  ", "dang thi hong")]
    [InlineData("Lập trình C# & .NET", "lap trinh c# & .net")]
    [InlineData("A\u0302n Giang", "an giang")]
    [InlineData(null, "")]
    [InlineData(" \r\n\t ", "")] 
    public void NormalizeForComparison_NormalizesVietnameseAndWhitespace(
        string? input,
        string expected)
    {
        var result = VietnameseStringHelper.NormalizeForComparison(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ContainsNormalized_MatchesTextWithoutRequiringVietnameseDiacritics()
    {
        var result = VietnameseStringHelper.ContainsNormalized(
            "Khóa học Lập trình nâng cao",
            "  lap   trinh ");

        Assert.True(result);
        Assert.False(VietnameseStringHelper.ContainsNormalized("Khóa học", "   "));
    }

    [Fact]
    public void EqualsNormalized_IgnoresDiacriticsCaseAndRepeatedWhitespace()
    {
        Assert.True(VietnameseStringHelper.EqualsNormalized(
            "  CÔNG   NGHỆ ",
            "cong nghe"));
        Assert.False(VietnameseStringHelper.EqualsNormalized(null, ""));
    }
}
