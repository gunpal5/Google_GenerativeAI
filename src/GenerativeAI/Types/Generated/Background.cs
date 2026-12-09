using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// Background transparency mode for generated images.
/// </summary>
/// <remarks>Generated from python-genai by scripts/drift/update_dtos.py.</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<Background>))]
public enum Background
{
    /// <summary>
    /// Default value. Treated as <c>AUTO</c>.
    /// </summary>
    BACKGROUND_UNSPECIFIED = 0,

    /// <summary>
    /// The model automatically decides whether the background is transparent or opaque based on the prompt. Supported when the output MIME type is <c>image/png</c>, <c>image/jpeg</c>, or unset (when unset, transparent images are returned as <c>image/png</c> and opaque images as <c>image/jpeg</c>).
    /// </summary>
    AUTO = 1,

    /// <summary>
    /// Generates an image with a transparent background. Supported when the output MIME type is <c>image/png</c> or unset (unset returns <c>image/png</c>); fails with <c>INVALID_ARGUMENT</c> when the output MIME type is <c>image/jpeg</c>.
    /// </summary>
    TRANSPARENT = 2,

    /// <summary>
    /// Generates an image with an opaque background.
    /// </summary>
    OPAQUE = 3
}
