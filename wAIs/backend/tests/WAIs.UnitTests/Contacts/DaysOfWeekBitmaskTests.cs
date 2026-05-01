using FluentAssertions;
using WAIs.Modules.Contacts.Domain;
using Xunit;

namespace WAIs.UnitTests.Contacts;

public class DaysOfWeekBitmaskTests
{
    [Fact]
    public void Combining_flags_yields_expected_int_value()
    {
        ContactDaysOfWeek mask = ContactDaysOfWeek.Monday | ContactDaysOfWeek.Wednesday | ContactDaysOfWeek.Friday;
        ((int)mask).Should().Be(1 + 4 + 16);
    }

    [Fact]
    public void HasFlag_works_for_each_individual_day()
    {
        ContactDaysOfWeek mask = ContactDaysOfWeek.Tuesday | ContactDaysOfWeek.Saturday;
        mask.HasFlag(ContactDaysOfWeek.Tuesday).Should().BeTrue();
        mask.HasFlag(ContactDaysOfWeek.Saturday).Should().BeTrue();
        mask.HasFlag(ContactDaysOfWeek.Monday).Should().BeFalse();
        mask.HasFlag(ContactDaysOfWeek.Sunday).Should().BeFalse();
    }

    [Fact]
    public void None_means_no_flags_set()
    {
        ContactDaysOfWeek mask = ContactDaysOfWeek.None;
        ((int)mask).Should().Be(0);
        mask.HasFlag(ContactDaysOfWeek.Monday).Should().BeFalse();
    }
}
