using FluentAssertions;
using SutoliTees.Common;
using Xunit;

namespace SutoliTees.Tests;

/// <summary>
/// instructions.md §Build item 9: lists that can grow are paged. The example in the paper is
/// <c>GET /leads?page=2&amp;stage=quotation&amp;owner=me</c>, so page numbering is one-based.
/// </summary>
public sealed class PageQueryTests
{
    [Fact]
    public void a_missing_page_is_the_first_page()
    {
        PageQuery.From(null, null, null).Page.Should().Be(1);
    }

    [Fact]
    public void page_zero_is_corrected_rather_than_rejected()
    {
        // A list endpoint answers 422 for a bad field, not for a page number that happens to be
        // below the first page.
        PageQuery.From(0, null, null).Page.Should().Be(1);
        PageQuery.From(-3, null, null).Page.Should().Be(1);
    }

    [Fact]
    public void a_missing_size_is_the_default()
    {
        PageQuery.From(1, null, null).Size.Should().Be(20);
    }

    [Fact]
    public void an_oversized_page_is_clamped()
    {
        // An unbounded page size is a denial-of-service in one query parameter.
        PageQuery.From(1, 100_000, null).Size.Should().Be(100);
    }

    [Fact]
    public void skip_is_the_zero_based_offset()
    {
        PageQuery.From(2, 20, null).Skip.Should().Be(20);
        PageQuery.From(1, 20, null).Skip.Should().Be(0);
    }

    [Fact]
    public void a_blank_sort_is_null()
    {
        PageQuery.From(1, 20, "   ").Sort.Should().BeNull();
    }

    [Fact]
    public void a_sort_is_trimmed()
    {
        PageQuery.From(1, 20, "  -created_at ").Sort.Should().Be("-created_at");
    }

    [Fact]
    public void total_pages_rounds_up()
    {
        new PageResult<int>([], 1, 20, 41).TotalPages.Should().Be(3);
        new PageResult<int>([], 1, 20, 40).TotalPages.Should().Be(2);
        new PageResult<int>([], 1, 20, 0).TotalPages.Should().Be(0);
    }
}
