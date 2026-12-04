using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using OmopTransformer.Annotations;
using OmopTransformer.Transformation;

namespace OmopTransformer.OxfordClinicalObservationsRespiratory;

[Description("Computes a stable 48-character key from all seven original source fields using the first 24 bytes of SHA-256. Identical rows share a key; changes to patient, timestamp, event, result, units or bounds produce a different key. This is record identity, not a source event ID.")]
internal class OxfordRespiratoryRecordIdentifier(
    string? patientIdentifier, string? timestamp, string? eventName, string? result,
    string? units, string? normalLow, string? normalHigh) : ISelector
{
    public object GetValue()
    {
        var source = JsonSerializer.Serialize(new[]
        {
            patientIdentifier, timestamp, eventName, result, units, normalLow, normalHigh
        });

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source)).AsSpan(0, 24));
    }
}
