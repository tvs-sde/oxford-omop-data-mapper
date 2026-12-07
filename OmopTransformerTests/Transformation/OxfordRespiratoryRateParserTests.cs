using System.Globalization;
using OmopTransformer.OxfordClinicalObservationsRespiratory;

namespace OmopTransformerTests.Transformation;

[TestClass]
public class OxfordRespiratoryRateParserTests
{
    [TestMethod]
    [DataRow("20 br/min", 20.0)]
    [DataRow("  12.5 BR/MIN  ", 12.5)]
    [DataRow("20br/min", 20.0)]
    [DataRow("18", 18.0)]
    [DataRow("1.2e1 br/min", 12.0)]
    [DataRow("0 br/min", 0.0)]
    public void GetValue_SupportedRate_ReturnsNumber(string text, double expected)
    {
        Assert.AreEqual(expected, new OxfordRespiratoryRateParser(text).GetValue());
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    [DataRow("br/min")]
    [DataRow("invalid br/min")]
    [DataRow("20 bpm")]
    [DataRow("<REDACTED>")]
    [DataRow("NaN br/min")]
    [DataRow("Infinity")]
    [DataRow("-Infinity br/min")]
    [DataRow("1e999 br/min")]
    public void GetValue_UnparseableOrNonfiniteRate_ReturnsNull(string? text)
    {
        Assert.IsNull(new OxfordRespiratoryRateParser(text).GetValue());
    }

    [TestMethod]
    public void GetValue_DifferentCurrentCulture_UsesInvariantNumberFormat()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");

            Assert.AreEqual(12.5, new OxfordRespiratoryRateParser("12.5 br/min").GetValue());
            Assert.IsNull(new OxfordRespiratoryRateParser("12,5 br/min").GetValue());
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }
}
