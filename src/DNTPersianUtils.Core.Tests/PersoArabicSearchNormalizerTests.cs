using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DNTPersianUtils.Core.Tests;

[TestClass]
public class PersoArabicSearchNormalizerTests
{
    [TestMethod]
    public void NormalizePersoArabicSearchText_Should_Map_Kurdish_Ae_And_Arabic_YeKe()
    {
        Assert.AreEqual("قهوه", "قەوە".NormalizePersoArabicSearchText());
        Assert.AreEqual("کیک", "كیك".NormalizePersoArabicSearchText());
    }

    [TestMethod]
    public void NormalizePersoArabicSearchText_Should_Preserve_Other_Kurdish_Letters()
    {
        Assert.AreEqual("سڵاو", "سڵاو".NormalizePersoArabicSearchText());
    }

    [TestMethod]
    public void NormalizePersoArabicSearchText_Should_Return_Empty_For_Null_Or_Whitespace()
    {
        Assert.AreEqual(string.Empty, PersoArabicSearchNormalizer.NormalizePersoArabicSearchText(null));
        Assert.AreEqual(string.Empty, "   ".NormalizePersoArabicSearchText());
    }
}
