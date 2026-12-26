using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DNTPersianUtils.Core.Tests;

[TestClass]
public class EquinoxCalculatorTests
{
    [TestMethod]
    public void Test_IsStartOfNewYear_Returns_Correct_Result()
    {
        var newYearStart = "1395/12/30 14:00:01".ToGregorianDateTime();
        var actual = newYearStart.Value.IsStartOfNewYear();

        Assert.AreEqual(true, actual);
    }

    [TestMethod]
    [DataRow(1900, SunEvent.AutumnalEquinox, "1900-09-23T12:20:40")]
    [DataRow(1900, SunEvent.WinterSolstice, "1900-12-22T06:41:44")]
    [DataRow(2100, SunEvent.AutumnalEquinox, "2100-09-22T22:03:05")]
    [DataRow(2100, SunEvent.WinterSolstice, "2100-12-21T19:53:58")]
    public void Test_GetSunEventUtc_Matches_Meeus(int year, SunEvent sunEvent, string expected)
    {
        var expectedTime = System.DateTime.Parse(expected, System.Globalization.CultureInfo.InvariantCulture);
        var actual = year.GetSunEventUtc(sunEvent);

        Assert.AreEqual(0, (actual - expectedTime).TotalSeconds, 1);
    }
}