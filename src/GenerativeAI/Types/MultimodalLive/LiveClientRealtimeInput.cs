using System.Text.Json.Serialization;

namespace GenerativeAI.Types;

/// <summary>
/// User input that is sent in real time.
/// This is different from <see cref="LiveClientContent"/> in a few ways:
/// - Can be sent continuously without interruption to model generation.
/// - If there is a need to mix data interleaved across the <see cref="LiveClientContent"/> and the <see cref="LiveClientRealtimeInput"/>, the server attempts to optimize for best response, but there are no guarantees.
/// - End of turn is not explicitly specified, but is rather derived from user activity (for example, end of speech).
/// - Even before the end of turn, the data is processed incrementally to optimize for a fast start of the response from the model.
/// - Is always direct user input that is sent in real time. Can be sent continuously without interruptions. The model automatically detects the beginning and the end of user speech and starts or terminates streaming the response accordingly. Data is processed incrementally as it arrives, minimizing latency.
/// </summary>
/// <seealso href="https://ai.google.dev/gemini-api/docs/multimodal-live#bidigeneratecontentrealtimeinput">See Official API Documentation</seealso>
public class LiveClientRealtimeInput
{
    /// <summary>
    /// Inlined bytes data for media input.
    /// </summary>
    /// <remarks>Deprecated by the Gemini API. Use <see cref="Audio"/>, <see cref="Video"/>, or <see cref="Text"/> instead.</remarks>
    [Obsolete("mediaChunks is deprecated by the Gemini API. Use Audio, Video, or Text instead.")]
    [JsonPropertyName("mediaChunks")]
    public Blob[]? MediaChunks { get; set; }

    /// <summary>
    /// Inline audio data sent in real time.
    /// </summary>
    [JsonPropertyName("audio")]
    public Blob? Audio { get; set; }

    /// <summary>
    /// Inline video data sent in real time.
    /// </summary>
    [JsonPropertyName("video")]
    public Blob? Video { get; set; }

    /// <summary>
    /// Text input sent in real time.
    /// </summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Indicates that the audio stream has ended, e.g. because the microphone was turned off.
    /// This should only be sent when automatic activity detection is enabled (which is the default).
    /// The client can reopen the stream by sending an audio message.
    /// Gemini Developer API only; not supported by Vertex AI.
    /// </summary>
    [JsonPropertyName("audioStreamEnd")]
    public bool? AudioStreamEnd { get; set; }

    /// <summary>
    /// Marks the start of user activity. This can only be sent if automatic (i.e. server-side) activity detection is disabled.
    /// </summary>
    [JsonPropertyName("activityStart")]
    public ActivityStart? ActivityStart { get; set; }

    /// <summary>
    /// Marks the end of user activity. This can only be sent if automatic (i.e. server-side) activity detection is disabled.
    /// </summary>
    [JsonPropertyName("activityEnd")]
    public ActivityEnd? ActivityEnd { get; set; }

    /// <summary>
    /// Optional. The media resolution to use for this input. If not specified, the setup's
    /// <see cref="GenerationConfig.MediaResolution"/> is used, or a default if the setup doesn't set one.
    /// </summary>
    [JsonPropertyName("mediaResolution")]
    public PartMediaResolution? MediaResolution { get; set; }
}