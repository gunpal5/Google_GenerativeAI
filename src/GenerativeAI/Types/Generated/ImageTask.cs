using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// Optional image task. If not set, the model decides what to do from the prompt and input images.
/// </summary>
/// <remarks>Generated from python-genai by scripts/drift/update_dtos.py.</remarks>
[JsonConverter(typeof(JsonStringEnumConverter<ImageTask>))]
public enum ImageTask
{
    /// <summary>
    /// The model decides what to do from the prompt and input images.
    /// </summary>
    TASK_UNSPECIFIED = 0,

    /// <summary>
    /// Upscales the input images to <c>image_size</c> without changing their content. Returns one image per input image, in input order.
    /// </summary>
    UPSCALE = 1,

    /// <summary>
    /// Generates an image as separate SVG layers.
    /// </summary>
    SVG_LAYERING = 2
}
