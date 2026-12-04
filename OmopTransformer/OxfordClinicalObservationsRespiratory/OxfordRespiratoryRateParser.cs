using System.Globalization;
using OmopTransformer.Annotations;
using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory;

[Description("Parses a respiratory rate, removing an optional br/min suffix.")]
internal class OxfordRespiratoryRateParser(string? text) : ISelector
{
    public object? GetValue()
    {
        var value = text?.Trim();
        if (value?.EndsWith("br/min", StringComparison.OrdinalIgnoreCase) == true)
        {
            value = value[..^6].Trim();
        }

        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) &&
            double.IsFinite(number))
        {
            return number;
        }

        return null;
    }
}
