using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory;

internal class OxfordRespiratoryBreathSoundsLookup : ILookup
{
    public Dictionary<string, ValueWithNote> Mappings { get; } = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Normal", new ValueWithNote("4069590", "Normal") },
        { "Abnormal", new ValueWithNote("4135493", "Abnormal") },
        { "Reduced", new ValueWithNote("4127781", "Reduced") }
    };

    public string[] ColumnNotes => ["Only supported source answers are selected by the query. Empty mapped values deliberately retain the original answer text without inventing a standard coded answer."];
}