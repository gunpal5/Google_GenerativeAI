using System.Text.Json;
using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// The specification for Omni LoRA model tuning. Not supported in the Gemini API.
/// </summary>
/// <remarks>Generated from python-genai by scripts/drift/update_dtos.py.</remarks>
public class OmniLoraTuningSpec
{
    /// <summary>
    /// The hyperparameters for Omni LoRA tuning.
    /// </summary>
    [JsonPropertyName("hyperParameters")]
    public OmniHyperParameters? HyperParameters { get; set; }

    /// <summary>
    /// The Cloud Storage path to the JSONL file containing the training dataset for Omni LoRA tuning.
    /// </summary>
    [JsonPropertyName("trainingDatasetUri")]
    public string? TrainingDatasetUri { get; set; }
}
