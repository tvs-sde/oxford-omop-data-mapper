using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory;

internal class YesNoLookup : ILookup
{
    public Dictionary<string, ValueWithNote> Mappings { get; } = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Yes", new ValueWithNote("4188539", "Yes") },
        { "No", new ValueWithNote("4188540", "No") }
    };

    public string[] ColumnNotes => [];
}