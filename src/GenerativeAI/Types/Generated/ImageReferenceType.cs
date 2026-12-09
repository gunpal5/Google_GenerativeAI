using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// How the model uses this image.
/// </summary>
/// <remarks>Generated from python-genai by scripts/drift/update_dtos.py.</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<ImageReferenceType>))]
public enum ImageReferenceType
{
    /// <summary>
    /// Default value. No masked-editing role is assigned to the image.
    /// </summary>
    REFERENCE_TYPE_UNSPECIFIED = 0,

    /// <summary>
    /// The image to edit; the mask is applied to it. At most one per turn. If no image is marked, the model selects the image to edit.
    /// </summary>
    BASE_IMAGE = 1,

    /// <summary>
    /// A mask over the base image. White pixels mark the area to edit. Exactly one per masked edit; must match the base image's size.
    /// </summary>
    MASK = 2
}
