using System.Text.Json;
using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// Metadata describing how the model uses an input image.
/// </summary>
/// <remarks>Generated from python-genai by scripts/drift/update_dtos.py.</remarks>
public class ImageMetadata
{
    /// <summary>
    /// Optional. How the model uses this image.
    /// </summary>
    [JsonPropertyName("referenceType")]
    public ImageReferenceType? ReferenceType { get; set; }
}
