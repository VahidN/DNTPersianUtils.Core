using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DNTPersianUtils.Core.Tests;

[TestClass]
public class DateTimeUtilsTests
{
    [TestMethod]
    public void Test_GetNext_And_GetPrevious_Return_Requested_Weekday_At_Midnight()
    {
        var monday = new DateTime(2026, 12, 28, 14, 30, 0);

        Assert.AreEqual(new DateTime(2027, 1, 1), monday.GetNext(DayOfWeek.Friday));
        Assert.AreEqual(new DateTime(2026, 12, 25), monday.GetPrevious(DayOfWeek.Friday));
        Assert.AreEqual(new DateTime(2027, 1, 3), monday.GetNext(DayOfWeek.Sunday));
        Assert.AreEqual(new DateTime(2026, 12, 27), monday.GetPrevious(DayOfWeek.Sunday));
    }

    [TestMethod]
    public void Test_GetNext_And_GetPrevious_Include_Today_With_Time()
    {
        var sunday = new DateTime(2027, 1, 3, 14, 30, 0);

        Assert.AreEqual(sunday, sunday.GetNext(DayOfWeek.Sunday));
        Assert.AreEqual(sunday, sunday.GetPrevious(DayOfWeek.Sunday));
    }

    [TestMethod]
    public void Test_GetNext_Excludes_Today()
    {
        var sunday = new DateTime(2027, 1, 3, 14, 30, 0);

        Assert.AreEqual(new DateTime(2027, 1, 10), sunday.GetNext(DayOfWeek.Sunday, includeToday: false));
    }

    [TestMethod]
    public void Test_GetPrevious_Excludes_Today()
    {
        var sunday = new DateTime(2027, 1, 3, 14, 30, 0);

        Assert.AreEqual(new DateTime(2026, 12, 27), sunday.GetPrevious(DayOfWeek.Sunday, includeToday: false));
    }

    [TestMethod]
    public void Test_GetAge_Returns_Correct_Age()
    {
        var now = DateTime.UtcNow;
        var dt = now.AddYears(-39);

        var actualAge = dt.GetAge(now);
        Assert.AreEqual(39, actualAge);
    }


    [TestMethod]
    public void Test_GetAgeUtc_Returns_Correct_Age()
    {
        var now = DateTime.UtcNow;
        var dt = now.AddYears(-39);

        var actualAge = dt.GetAge();
        Assert.AreEqual(39, actualAge);
    }

    [TestMethod]
    public void Test_GetAgeLocal_Returns_Correct_Age()
    {
        var now = DateTime.Now;
        var dt = now.AddYears(-39);

        var actualAge = dt.GetAge();
        Assert.AreEqual(39, actualAge);
    }

    [TestMethod]
    public void Test_IsLastDayOfTheMonth_Returns_True_With_Any_Time()
    {
       var esfand29 = new DateTime(2026, 3, 20, 14, 30, 0);
       Assert.IsTrue(esfand29.IsLastDayOfTheMonth());
    }

    [TestMethod]
    public void Test_IsLastDayOfTheMonth_Returns_False_For_Previous_Day()
    {
       var esfand28 = new DateTime(2026, 3, 19);
       Assert.IsFalse(esfand28.IsLastDayOfTheMonth());
    }    
}
