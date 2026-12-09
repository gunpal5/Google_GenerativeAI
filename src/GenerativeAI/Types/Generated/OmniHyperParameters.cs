using System.Text.Json;
using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// Hyperparameters for Omni LoRA tuning. Not supported in the Gemini API.
/// </summary>
/// <remarks>Generated from python-genai by scripts/drift/update_dtos.py.</remarks>
public class OmniHyperParameters
{
    /// <summary>
    /// The adapter size used for Omni LoRA tuning.
    /// </summary>
    [JsonPropertyName("adapterSize")]
    public AdapterSize? AdapterSize { get; set; }

    /// <summary>
    /// The number of complete passes the model makes over the entire training dataset.
    /// </summary>
    [JsonPropertyName("epochCount")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long? EpochCount { get; set; }

    /// <summary>
    /// A multiplier applied to the default learning rate.
    /// </summary>
    [JsonPropertyName("learningRateMultiplier")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public double? LearningRateMultiplier { get; set; }

    /// <summary>
    /// The tuning task for Omni LoRA tuning.
    /// </summary>
    [JsonPropertyName("tuningTask")]
    public TuningTask? TuningTask { get; set; }
}
